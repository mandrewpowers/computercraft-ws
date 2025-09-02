using Serilog;
using SharpFileSystem;
using SharpFileSystem.FileSystems;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using System.Collections.Concurrent;

namespace ComputerCraft_WS {
    [XmlRoot("Instances"), Serializable()]
    public class Instance : IFileSystem, IDisposable {
        static readonly ILogger Log = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .Enrich.WithProperty("source", "instance")
            .WriteTo.Logger(Serilog.Log.Logger)
            .CreateLogger();

        private bool _disposed;

        private PhysicalFileSystem fileSystem = null;
        private FileSystemWatcher fileSystemWatcher = null;
        private TaskDeduplicator fileSystemUpdates = new TaskDeduplicator() { DefaultDelayMs = 750 }; // TODO: Configurable

        public string Name { get; set; }

        private string _rootPath = null;
        public string RootPath {
            get => _rootPath;
            set {
                _rootPath = value;
                this.RebuildUnderlyingFileSystem();
            }
        }

        public string Password { get; set; }

        [XmlIgnore]
        public ConcurrentDictionary<ConnectionManager.Connection, bool> Connections = new ConcurrentDictionary<ConnectionManager.Connection, bool>();

        public event EventHandler<(FileSystemEventArgs, FileSystemPath)> Changed;
        public event EventHandler<(FileSystemEventArgs, FileSystemPath)> Created;
        public event EventHandler<(FileSystemEventArgs, FileSystemPath)> Deleted;
        public event EventHandler<(RenamedEventArgs, FileSystemPath)> Renamed;

        [XmlIgnore]
        public bool IsWatching { get => this.fileSystemWatcher?.EnableRaisingEvents ?? false; }

        private void RebuildUnderlyingFileSystem() {
            if (this._disposed) return;

            // (Re-)build virtual file system
            if (this.fileSystem != null) {
                this.fileSystem.Dispose();
                this.fileSystem = null;
            }

            this.fileSystem = new PhysicalFileSystem(this._rootPath);
        }

        public bool StartWatching() {
            if (this.fileSystemWatcher != null || this._disposed) return false;

            var watcher = this.fileSystemWatcher = new FileSystemWatcher(this.RootPath) {
                NotifyFilter = NotifyFilters.CreationTime
                             | NotifyFilters.DirectoryName
                             | NotifyFilters.FileName
                             | NotifyFilters.LastWrite
                             | NotifyFilters.Size,
                IncludeSubdirectories = true,
                EnableRaisingEvents = true,
                InternalBufferSize = 65536
            };

            watcher.Changed += (sender, e) => this.fileSystemUpdates.QueueTask(e.FullPath, task => this.OnChanged(sender, e));
            watcher.Created += (sender, e) => this.fileSystemUpdates.QueueTask(e.FullPath, task => this.OnCreated(sender, e));
            watcher.Deleted += (sender, e) => this.fileSystemUpdates.QueueTask(e.FullPath, task => this.OnDeleted(sender, e));
            watcher.Renamed += (sender, e) => this.fileSystemUpdates.QueueTask(e.FullPath, task => this.OnRenamed(sender, e));
            watcher.Error += (sender, e) =>
                Log.Error(e.GetException(), "Unexpected exception from file system watcher!");

            return true;
        }

        public void StopWatching() {
            if (this.fileSystemWatcher == null) return;
            this.fileSystemWatcher.EnableRaisingEvents = false;
            this.fileSystemWatcher.Dispose();
            this.fileSystemWatcher = null;
        }

        private FileSystemPath GetVFSPath(string fullPath, bool isDirectory = false) {
            return isDirectory ? this.fileSystem.GetVirtualDirectoryPath(fullPath) : this.fileSystem.GetVirtualFilePath(fullPath);
        }

        private void OnChanged(object sender, FileSystemEventArgs e) {
            try {
                var virtualPath = this.GetVFSPath(e.FullPath);

                ConnectionManager.Protocol.BaseMessage message = null;
                if (virtualPath.IsFile) {
                    var crc32 = new System.IO.Hashing.Crc32();
                    using (var file = new BinaryReader(this.OpenFile(virtualPath, FileAccess.Read))) {
                        byte[] bytes = null;
                        while ((bytes = file.ReadBytes(4096)).Length > 0) {
                            crc32.Append(bytes);
                        }
                    }

                    message = new ConnectionManager.Protocol.ItemModified.FileModified() {
                        Instance = this.Name,
                        Operation = ConnectionManager.Protocol.ItemModified.Operations.Changed,
                        Path = virtualPath.Path,
                        Crc = crc32.GetCurrentHashAsUInt32(),
                    };
                } else if (virtualPath.IsDirectory) {
                    message = new ConnectionManager.Protocol.ItemModified.DirectoryModified() {
                        Instance = this.Name,
                        Operation = ConnectionManager.Protocol.ItemModified.Operations.Changed,
                        Path = virtualPath.Path,
                    };
                }

                foreach (var connection in this.Connections.Keys) {
                    connection.Send(message);
                }

                this.Changed?.Invoke(this, (e, virtualPath));

                Log.Information($"File changed: {e.FullPath} (virtual: {virtualPath.Path}, reason: {e.ChangeType})");
            } catch (ArgumentException) {
            } catch (Exception exception) {
                Log.Error(exception, "Unexpected exception handling file change event!");
            }
        }

        private void OnCreated(object sender, FileSystemEventArgs e) {
            try {
                var virtualPath = GetVFSPath(e.FullPath);

                ConnectionManager.Protocol.BaseMessage message = null;
                if (virtualPath.IsFile) {
                    message = new ConnectionManager.Protocol.ItemModified.FileModified() {
                        Instance = this.Name,
                        Operation = ConnectionManager.Protocol.ItemModified.Operations.Created,
                        Path = virtualPath.Path,
                    };
                } else if (virtualPath.IsDirectory) {
                    message = new ConnectionManager.Protocol.ItemModified.DirectoryModified() {
                        Instance = this.Name,
                        Operation = ConnectionManager.Protocol.ItemModified.Operations.Created,
                        Path = virtualPath.Path,
                    };
                }

                foreach (var connection in this.Connections.Keys) {
                    connection.Send(message);
                }

                this.Created?.Invoke(this, (e, virtualPath));

                Log.Information($"File created: {e.FullPath} ({virtualPath.Path})");
            } catch (ArgumentException) {
            } catch (Exception exception) {
                Log.Error(exception, "Unexpected exception handling file creation event!");
            }
        }

        private void OnDeleted(object sender, FileSystemEventArgs e) {
            try {
                var virtualPath = GetVFSPath(e.FullPath);

                ConnectionManager.Protocol.BaseMessage message = null;
                if (virtualPath.IsFile) {
                    message = new ConnectionManager.Protocol.ItemModified.FileModified() {
                        Instance = this.Name,
                        Operation = ConnectionManager.Protocol.ItemModified.Operations.Deleted,
                        Path = virtualPath.Path,
                    };
                } else if (virtualPath.IsDirectory) {
                    message = new ConnectionManager.Protocol.ItemModified.DirectoryModified() {
                        Instance = this.Name,
                        Operation = ConnectionManager.Protocol.ItemModified.Operations.Deleted,
                        Path = virtualPath.Path,
                    };
                }

                foreach (var connection in this.Connections.Keys) {
                    connection.Send(message);
                }

                this.Deleted?.Invoke(this, (e, virtualPath));

                Log.Information($"File deleted: {e.FullPath} ({virtualPath.Path})");
            } catch (ArgumentException) {
            } catch (Exception exception) {
                Log.Error(exception, "Unexpected exception handling file deleted event!");
            }
        }

        private void OnRenamed(object sender, RenamedEventArgs e) {
            try {
                var virtualPath = GetVFSPath(e.FullPath);

                ConnectionManager.Protocol.BaseMessage message = null;
                if (virtualPath.IsFile) {
                    message = new ConnectionManager.Protocol.ItemModified.FileModified() {
                        Instance = this.Name,
                        Operation = ConnectionManager.Protocol.ItemModified.Operations.Renamed,
                        Path = virtualPath.Path,
                    };
                } else if (virtualPath.IsDirectory) {
                    message = new ConnectionManager.Protocol.ItemModified.DirectoryModified() {
                        Instance = this.Name,
                        Operation = ConnectionManager.Protocol.ItemModified.Operations.Renamed,
                        Path = virtualPath.Path,
                    };
                }

                foreach (var connection in this.Connections.Keys) {
                    connection.Send(message);
                }

                this.Renamed?.Invoke(this, (e, virtualPath));

                Log.Information($"File renamed: {e.FullPath} ({virtualPath.Path})");
            } catch (ArgumentException) {
            } catch (Exception exception) {
                Log.Error(exception, "Unexpected exception handling file rename event!");
            }
        }

        protected virtual void Dispose(bool disposing) {
            if (!_disposed) {
                _disposed = true;

                if (disposing) {
                    this.StopWatching();

                    if (this.fileSystem != null) {
                        this.fileSystem.Dispose();
                        this.fileSystem = null;
                    }
                }
            }
        }

        public void Dispose() {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        public ICollection<FileSystemPath> GetEntities(FileSystemPath path) {
            if (this._disposed) throw new ObjectDisposedException("Instance");
            if (this.fileSystem == null) throw new InvalidOperationException("Root path not set!");
            return this.fileSystem.GetEntities(path);
        }

        public bool Exists(FileSystemPath path) {
            if (this._disposed) throw new ObjectDisposedException("Instance");
            if (this.fileSystem == null) throw new InvalidOperationException("Root path not set!");
            return this.fileSystem.Exists(path);
        }

        public Stream CreateFile(FileSystemPath path) {
            if (this._disposed) throw new ObjectDisposedException("Instance");
            if (this.fileSystem == null) throw new InvalidOperationException("Root path not set!");
            return this.fileSystem.CreateFile(path);
        }

        public Stream OpenFile(FileSystemPath path, FileAccess access) {
            if (this._disposed) throw new ObjectDisposedException("Instance");
            if (this.fileSystem == null) throw new InvalidOperationException("Root path not set!");
            return this.fileSystem.OpenFile(path, access);
        }

        public void CreateDirectory(FileSystemPath path) {
            if (this._disposed) throw new ObjectDisposedException("Instance");
            if (this.fileSystem == null) throw new InvalidOperationException("Root path not set!");
            this.fileSystem.CreateDirectory(path);
        }

        public void Delete(FileSystemPath path) {
            if (this._disposed) throw new ObjectDisposedException("Instance");
            if (this.fileSystem == null) throw new InvalidOperationException("Root path not set!");
            this.fileSystem.Delete(path);
        }

        public FileSystemInfo Info(FileSystemPath path) {
            if (this._disposed) throw new ObjectDisposedException("Instance");
            if (this.fileSystem == null) throw new InvalidOperationException("Root path not set!");

            var physicalPath = this.fileSystem.GetPhysicalPath(path);
            if (path.IsFile) {
                return new FileInfo(physicalPath);
            } else if (path.IsDirectory) {
                return new DirectoryInfo(physicalPath);
            }

            throw new ArgumentException("Invalid path!");
        }
    }
}
