using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using SharpFileSystem;
using System.IO;
using System.Text;
using System.Runtime.Serialization;

namespace ComputerCraft_WS {
    public partial class ConnectionManager {
        public static class Protocol {
            public static ImmutableDictionary<string, Type> MessageTypes = new Dictionary<string, Type> {
                { "ping", typeof(Ping) },
                { "pong", typeof(Pong) },
                { "error", typeof(Error) },
                { "ok", typeof(Ok) },
                { "file_modified", typeof(ItemModified.FileModified) },
                { "directory_modified", typeof(ItemModified.DirectoryModified) },
                { "subscribe", typeof(SubscribeRequest) },
                { "unsubscribe", typeof(UnsubscribeRequest) },
                { "manifest", typeof(ManifestRequest) },
                { "file", typeof(ItemRequest.FileRequest) },
                { "directory", typeof(ItemRequest.DirectoryRequest) },
            }.ToImmutableDictionary();

            [JsonObject(NamingStrategyType=typeof(CamelCaseNamingStrategy))]
            public abstract class BaseMessage {
                [JsonIgnore]
                public Connection Connection { get; set; }

                public virtual Task Handle() { return Task.CompletedTask; }

                [JsonProperty(Required=Required.Always)]
                public abstract string Type { get; }

                [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
                public string RequestId { get; set; }
            }

            public class Ping : BaseMessage {
                public override string Type => "ping";

                public override async Task Handle() {
                    await this.Connection.Send(JObject.FromObject(new Pong()));
                }
            }

            public class Pong : BaseMessage {
                public override string Type => "pong";

#pragma warning disable CS1998
                public override async Task Handle() {
#pragma warning restore CS1998
                    this.Connection?.ResetHeartbeatFailures();
                }
            }

            public class Error : BaseMessage {
                public override string Type => "error";

                [JsonConverter(typeof(StringEnumConverter), typeof(SnakeCaseNamingStrategy))]
                public Codes Code {
                    get => this._code;
                    set {
                        this._code = value;
                        if (this.Message == null && Error.CodeDescriptions.TryGetValue(value, out var codeMessage)) {
                            this.Message = codeMessage;
                        }
                    }
                }
                private Codes _code;

                public string Message { get; set; }

                [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
                public bool Unrecoverable { get; set; }

                public enum Codes {
                    ServerError,
                    ProtocolError,
                    InvalidRequest,
                }

                public static IDictionary<Codes, string> CodeDescriptions = new Dictionary<Codes, string>() {
                    { Codes.ServerError, "An unexpected server error occurred." },
                    { Codes.ProtocolError, "Last message was in violation of the expected protocol." },
                    { Codes.InvalidRequest, "Last message contained an invalid request." },
                }.ToImmutableDictionary();

                public class Exception : ApplicationException {
                    public Error Error { get; private set; }
                    public Exception(Error error, System.Exception innerException = null) : base(error.Message, innerException) {
                        this.Error = error;
                    }
                }
            }

            public class Ok : BaseMessage {
                public override string Type => "ok";
            }

            public abstract class ItemModified : BaseMessage {
                public string Instance { get; set; }

                public string Path { get; set; }

                [JsonConverter(typeof(StringEnumConverter), typeof(SnakeCaseNamingStrategy))]
                public Operations Operation { get; set; }

                public enum Operations {
                    Created,
                    Renamed,
                    Changed,
                    Deleted,
                }

                public class FileModified : ItemModified {
                    public override string Type => "file_modified";
                    public uint Crc { get; set; }
                }

                public class DirectoryModified : ItemModified {
                    public override string Type => "directory_modified";
                }
            }

            public abstract class BaseRequestMessage : BaseMessage {
                [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
                public string Instance { get; set; }

                [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
                public string Password { get; set; }

                protected Instance LookupAndAuth() {
                    // TODO: Instances should not be in the form
                    if (
                        this.Instance == null ||
                        this.Instance.Length == 0 ||
                        !MainWindow.Instances.TryGetValue(this.Instance, out var instance) ||
                        (instance.Password.Length > 0 && this.Password != instance.Password && !instance.Connections.ContainsKey(this.Connection))
                    ) {
                        throw new Protocol.Error.Exception(new Protocol.Error() {
                            RequestId = this.RequestId,
                            Code = Protocol.Error.Codes.InvalidRequest,
                            Message = $"Unknown instance '{this.Instance}' or auth error.",
                            Unrecoverable = false,
                        });
                    }
                    return instance;
                }
            }

            public class SubscribeRequest : BaseRequestMessage {
                public override string Type => "subscribe";

                public override async Task Handle() {
                    var instance = this.LookupAndAuth();
                    instance.Connections[this.Connection] = true;
                    await this.Connection.Send(new SubscribeResponse() {
                        RequestId = this.RequestId,
                        Instance = this.Instance,
                    });
                }

                public class SubscribeResponse : BaseMessage {
                    public override string Type => "subscribe";
                    public string Instance { get; set; }
                }
            }

            public class UnsubscribeRequest : BaseRequestMessage {
                public override string Type => "unsubscribe";

                public override async Task Handle() {
                    var instance = this.LookupAndAuth();
                    instance.Connections.TryRemove(this.Connection, out _);
                    await this.Connection.Send(new UnsubscribeResponse() {
                        RequestId = this.RequestId,
                        Instance = this.Instance,
                        Deleted = false,
                    });
                }

                public class UnsubscribeResponse : BaseMessage {
                    public override string Type => "unsubscribe";
                    public string Instance { get; set; }
                    [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
                    public bool Deleted { get; set; }
                }
            }

            public class ManifestRequest : BaseRequestMessage {
                public override string Type => "manifest";

                [JsonProperty(Required = Required.Always)]
                [JsonConverter(typeof(StringEnumConverter), typeof(SnakeCaseNamingStrategy))]
                public Operations Operation { get; set; }

                public bool ShouldSerializeInstance() {
                    return this.Operation != Operations.List;
                }
                public bool ShouldSerializePassword() {
                    return this.Operation != Operations.List;
                }

                private JObject BuildContentsTree(IFileSystem fileSystem, FileSystemPath path) {
                    var contents = new JObject();
                    foreach (var entity in fileSystem.GetEntities(path)) {
                        if (entity.IsFile) {
                            contents.Add(entity.EntityName, new JValue(entity.Path));
                        } else if (entity.IsDirectory) {
                            contents.Add(entity.EntityName, BuildContentsTree(fileSystem, entity));
                        }
                    }
                    return contents;
                }

                public override async Task Handle() {
                    switch (this.Operation) {
                        case Operations.List:
                            await this.Connection.Send(new ManifestResponse() {
                                RequestId = this.RequestId,
                                Instance = null,
                                Data = MainWindow.Instances.Keys.ToArray(),
                            });
                            break;
                        case Operations.Contents:
                            var instance = this.LookupAndAuth();
                            await this.Connection.Send(new ManifestResponse() {
                                RequestId = this.RequestId,
                                Instance = instance.Name,
                                Data = BuildContentsTree(instance, FileSystemPath.Root),
                            });
                            break;
                    }
                }

                public class ManifestResponse : BaseMessage {
                    public override string Type => "manifest";

                    [JsonConverter(typeof(StringEnumConverter), typeof(SnakeCaseNamingStrategy))]
                    public Operations Operation { get; set; }

                    public string Instance { get; set; }

                    public object Data { get; set; }
                }

                public enum Operations {
                    List,
                    Contents,
                }
            }

            [JsonObject(NamingStrategyType = typeof(CamelCaseNamingStrategy), ItemNullValueHandling = NullValueHandling.Ignore)]
            public class FileData {
                public long Offset { get; set; }

                public long TotalLength { get; set; }

                public string Chunk { get; set; }

                public int ChunkLength { get; set; }

                public Encodings Encoding { get; set; }

                public enum Encodings {
                    [EnumMember(Value="base64")]
                    Base64,
                }

                public void Validate(string requestId = null) {
                    // Defaults
                    if (this.ChunkLength == 0) {
                        this.ChunkLength = 4096;
                    }

                    // Validation
                    if (this.ChunkLength < 0 || this.ChunkLength > 4096 /* TODO: Configurable */) {
                        throw new Protocol.Error.Exception(new Protocol.Error() {
                            RequestId = requestId,
                            Code = Protocol.Error.Codes.InvalidRequest,
                            Message = $"File data 'length' must be within [1, 4096]!",
                            Unrecoverable = false,
                        });
                    }
                }
            }

            public abstract class ItemRequest : BaseRequestMessage {
                [JsonProperty(Required=Required.Always)]
                public string Path { get; set; }

                [JsonProperty(Required=Required.Always)]
                [JsonConverter(typeof(StringEnumConverter), typeof(SnakeCaseNamingStrategy))]
                public Operations Operation { get; set; }

                public enum Operations {
                    Fetch,
                    Create,
                    Rename,
                    Change,
                    Delete,
                    Info,
                }

                [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
                public FileData Data { get; set; }

                /*[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
                public string NewPath { get; set; }*/

                public class FileRequest : ItemRequest {
                    public override string Type => "file";

                    public override async Task Handle() {
                        if (this.Path == null || this.Path.Length == 0) {
                            throw new Protocol.Error.Exception(new Protocol.Error() {
                                RequestId = this.RequestId,
                                Code = Protocol.Error.Codes.InvalidRequest,
                                Message = "No path specified.",
                                Unrecoverable = false,
                            });
                        }

                        if (!FileSystemPath.IsRooted(this.Path)) {
                            throw new Protocol.Error.Exception(new Protocol.Error() {
                                RequestId = this.RequestId,
                                Code = Protocol.Error.Codes.InvalidRequest,
                                Message = "Invalid path specified.",
                                Unrecoverable = false,
                            });
                        }

                        var instance = this.LookupAndAuth();
                        var path = FileSystemPath.Parse(this.Path);

                        if (!path.IsFile) {
                            throw new Protocol.Error.Exception(new Protocol.Error() {
                                RequestId = this.RequestId,
                                Code = Protocol.Error.Codes.InvalidRequest,
                                Message = "Invalid path for file request!",
                                Unrecoverable = false,
                            });
                        }

                        switch (this.Operation) {
                            case Operations.Fetch:
                                if (!instance.Exists(path)) {
                                    throw new Protocol.Error.Exception(new Protocol.Error() {
                                        RequestId = this.RequestId,
                                        Code = Protocol.Error.Codes.InvalidRequest,
                                        Message = "File not found.",
                                        Unrecoverable = false,
                                    });
                                }

                                using (var file = instance.OpenFile(path, FileAccess.Read)) {
                                    this.Data.Validate(this.RequestId);

                                    if (this.Data.Encoding == FileData.Encodings.Base64) {
                                        var buffer = new byte[this.Data.ChunkLength];
                                        this.Data.Offset = file.Seek(this.Data.Offset, SeekOrigin.Begin);
                                        this.Data.ChunkLength = file.Read(buffer, 0, buffer.Length);
                                        this.Data.Chunk = Convert.ToBase64String(buffer, 0, this.Data.ChunkLength);
                                        this.Data.TotalLength = file.Length;
                                    } else {
                                        throw new Protocol.Error.Exception(new Protocol.Error() {
                                            RequestId = this.RequestId,
                                            Code = Protocol.Error.Codes.InvalidRequest,
                                            Message = "Only binary transfers using base64 are supported!",
                                            Unrecoverable = false,
                                        });
                                    }
                                    
                                    await this.Connection.Send(new FileResponse() {
                                        RequestId = this.RequestId,
                                        Operation = this.Operation,
                                        Path = this.Path,
                                        Data = this.Data,
                                    });
                                }
                                return;

                            case Operations.Change:
                                // TODO: Fetch updates from client
                                //break;

                            case Operations.Create:
                                // TODO: Fetch updates from client
                                //break;

                            case Operations.Delete:
                                //instance.Delete(FileSystemPath.Parse(this.Path));
                                //break;

                            case Operations.Rename:
                                /*if (this.NewPath == null || this.NewPath.Length == 0) {
                                    throw new Protocol.Error.Exception(new Protocol.Error() {
                                        RequestId = this.RequestId,
                                        Code = Protocol.Error.Codes.InvalidRequest,
                                        Message = "Missing 'newPath' for file rename!",
                                        Unrecoverable = false,
                                    });
                                }
                                instance.Move(FileSystemPath.Parse(this.Path), instance, );*/
                                //break;

                                throw new Protocol.Error.Exception(new Protocol.Error() {
                                    RequestId = this.RequestId,
                                    Code = Protocol.Error.Codes.InvalidRequest,
                                    Message = "Client initiated updates are not supported yet!",
                                    Unrecoverable = false,
                                });

                            case Operations.Info:
                                if (!instance.Exists(path)) {
                                    throw new Protocol.Error.Exception(new Protocol.Error() {
                                        RequestId = this.RequestId,
                                        Code = Protocol.Error.Codes.InvalidRequest,
                                        Message = "File not found.",
                                        Unrecoverable = false,
                                    });
                                }

                                var info = instance.Info(path) as FileInfo;
                                if (info == null) {
                                    throw new Protocol.Error.Exception(new Protocol.Error() {
                                        RequestId = this.RequestId,
                                        Code = Protocol.Error.Codes.ServerError,
                                        Message = "Unable to retrieve file system info!",
                                        Unrecoverable = false,
                                    });
                                }

                                var crc32 = new System.IO.Hashing.Crc32();
                                using (var file = new BinaryReader(instance.OpenFile(path, FileAccess.Read))) {
                                    byte[] bytes = null;
                                    while ((bytes = file.ReadBytes(4096)).Length > 0) {
                                        crc32.Append(bytes);
                                    }
                                }

                                await this.Connection.Send(new InfoResponse() {
                                    RequestId = this.RequestId,
                                    Operation = this.Operation,
                                    Path = this.Path,
                                    Data = new InfoData() {
                                        CreatedAt = ((DateTimeOffset) info.CreationTimeUtc).ToUnixTimeSeconds(),
                                        LastModifiedAt = ((DateTimeOffset)info.LastWriteTimeUtc).ToUnixTimeSeconds(),
                                        Length = info.Length,
                                        ReadOnly = info.Attributes.HasFlag(FileAttributes.ReadOnly),
                                        Crc = crc32.GetCurrentHashAsUInt32(),
                                    },
                                });

                                break;
                        }

                        await this.Connection.Send(new Protocol.Error() {
                            RequestId = this.RequestId,
                            Code = Error.Codes.ServerError,
                            Message = "Unhandled operation!",
                            Unrecoverable = false,
                        });
                    }
                }

                public class DirectoryRequest: ItemRequest {
                    public override string Type => "directory";

                    public override async Task Handle() {
                        if (this.Path == null || this.Path.Length == 0) {
                            throw new Protocol.Error.Exception(new Protocol.Error() {
                                RequestId = this.RequestId,
                                Code = Protocol.Error.Codes.InvalidRequest,
                                Message = "No path specified.",
                                Unrecoverable = false,
                            });
                        }

                        var instance = this.LookupAndAuth();
                        var path = FileSystemPath.Parse(this.Path);

                        if (!path.IsDirectory) {
                            throw new Protocol.Error.Exception(new Protocol.Error() {
                                RequestId = this.RequestId,
                                Code = Protocol.Error.Codes.InvalidRequest,
                                Message = "Invalid path for directory request!",
                                Unrecoverable = false,
                            });
                        }

                        switch (this.Operation) {
                            case Operations.Fetch:
                                throw new Protocol.Error.Exception(new Protocol.Error() {
                                    RequestId = this.RequestId,
                                    Code = Protocol.Error.Codes.InvalidRequest,
                                    Message = "Directories do not support the fetch operation.",
                                    Unrecoverable = false,
                                });

                            case Operations.Change:
                                throw new Protocol.Error.Exception(new Protocol.Error() {
                                    RequestId = this.RequestId,
                                    Code = Protocol.Error.Codes.InvalidRequest,
                                    Message = "Directories do not support the change operation.",
                                    Unrecoverable = false,
                                });

                            case Operations.Create:
                                //instance.CreateDirectoryRecursive(FileSystemPath.Parse(this.Path));
                                //break;

                            case Operations.Delete:
                                //instance.Delete(FileSystemPath.Parse(this.Path));
                                //break;

                            case Operations.Rename:
                                /*if (this.NewPath == null || this.NewPath.Length == 0) {
                                    throw new Protocol.Error.Exception(new Protocol.Error() {
                                        RequestId = this.RequestId,
                                        Code = Protocol.Error.Codes.InvalidRequest,
                                        Message = "No destination path specified!",
                                        Unrecoverable = false,
                                    });
                                }
                                instance.Move(FileSystemPath.Parse(this.Path), instance, FileSystemPath.Parse(this.NewPath));*/
                                //break;

                                throw new Protocol.Error.Exception(new Protocol.Error() {
                                    RequestId = this.RequestId,
                                    Code = Protocol.Error.Codes.InvalidRequest,
                                    Message = "Client initiated updates are not supported yet!",
                                    Unrecoverable = false,
                                });

                            case Operations.Info:
                                if (!instance.Exists(path)) {
                                    throw new Protocol.Error.Exception(new Protocol.Error() {
                                        RequestId = this.RequestId,
                                        Code = Protocol.Error.Codes.InvalidRequest,
                                        Message = "Directory not found.",
                                        Unrecoverable = false,
                                    });
                                }

                                var info = instance.Info(path) as DirectoryInfo;
                                if (info == null) {
                                    throw new Protocol.Error.Exception(new Protocol.Error() {
                                        RequestId = this.RequestId,
                                        Code = Protocol.Error.Codes.ServerError,
                                        Message = "Unable to retrieve file system info!",
                                        Unrecoverable = false,
                                    });
                                }

                                await this.Connection.Send(new InfoResponse() {
                                    RequestId = this.RequestId,
                                    Operation = this.Operation,
                                    Path = this.Path,
                                    Data = new InfoData() {
                                        CreatedAt = ((DateTimeOffset)info.CreationTimeUtc).ToUnixTimeSeconds(),
                                        LastModifiedAt = ((DateTimeOffset)info.LastWriteTimeUtc).ToUnixTimeSeconds(),
                                        Length = 0,
                                        ReadOnly = info.Attributes.HasFlag(FileAttributes.ReadOnly),
                                    },
                                });

                                break;
                        }

                        await this.Connection.Send(new Protocol.Error() {
                            RequestId = this.RequestId,
                            Code = Error.Codes.ServerError,
                            Message = "Unhandled operation!",
                            Unrecoverable = false,
                        });
                    }
                }

                public abstract class ItemResponse<T> : BaseMessage {

                    [JsonConverter(typeof(StringEnumConverter), typeof(SnakeCaseNamingStrategy))]
                    public Operations Operation { get; set; }

                    public string Path { get; set; }

                    [JsonProperty(NullValueHandling=NullValueHandling.Ignore)]
                    public T Data { get; set; }
                }

                public class FileResponse : ItemResponse<FileData> {
                    public override string Type => "file";
                }

                public class DirectoryResponse : ItemResponse<FileData> {
                    public override string Type => "directory";
                }

                [JsonObject(NamingStrategyType = typeof(CamelCaseNamingStrategy), ItemNullValueHandling = NullValueHandling.Ignore)]
                public class InfoData {
                    public long CreatedAt { get; set; }

                    public long LastModifiedAt { get; set; }

                    public long Length { get; set; }

                    public bool ReadOnly { get; set; }

                    public uint Crc { get; set; }
                }

                public class InfoResponse : ItemResponse<InfoData> {
                    public override string Type => "info";

                }
            }
        }
    }
}
