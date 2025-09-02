using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ComputerCraft_WS {
    public partial class ConnectionManager {
        public class Connection {
            private ConnectionManager manager;
            private HttpListenerWebSocketContext ctx = null;

            public HttpListenerWebSocketContext Context { get => this.ctx; }
            public WebSocket WebSocket { get => this.ctx.WebSocket; }

            private System.Timers.Timer heartbeatTimer = null;
            private DateTime heartbeatLastResponse = DateTime.Now;
            private int heartbeatFailures = 0;

            private struct MessageQueueEntry {
                public ArraySegment<byte> Buffer;
                public WebSocketMessageType MessageType;
                public bool EndOfMessage;
                public TaskCompletionSource<bool> TaskCompletionSource;
                public Task PendingSendTask;
            }
            private Queue<MessageQueueEntry> messageQueue = new Queue<MessageQueueEntry>();

            public Connection(ConnectionManager manager, HttpListenerWebSocketContext ctx) {
                this.manager = manager;
                this.ctx = ctx;
                this.StartHeartbeatTimer();
            }

            private void StartHeartbeatTimer() {
                this.heartbeatTimer = new System.Timers.Timer() {
                    Interval = 60 * 1000,
                    AutoReset = true,
                    Enabled = true,
                };
                this.heartbeatTimer.Elapsed += (sender, e) => this.PerformHeartbeat();
                this.PerformHeartbeat(false);
            }

            private void StopHeartbeatTimer() {
                this.heartbeatTimer.Stop();
            }

            public async Task Close() {
                this.StopHeartbeatTimer();
                if (this.WebSocket.State == WebSocketState.Connecting || this.WebSocket.State == WebSocketState.Open) {
                    await this.WebSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Server shutdown", CancellationToken.None);
                    Log.Information("Closed WebSocket");
                } else {
                    Log.Information("WebSocket has closed");
                }
            }

            private async void PerformHeartbeat(bool checkForFailure = true) {
                if (checkForFailure && (DateTime.Now - this.heartbeatLastResponse).TotalMilliseconds >= this.heartbeatTimer.Interval) {
                    this.heartbeatFailures++;
                    if (this.heartbeatFailures > 3) {
                        var message = "Too many missed heartbeats";

                        await this.Send(new Protocol.Error() {
                            Code = Protocol.Error.Codes.ProtocolError,
                            Message = message,
                            Unrecoverable = true,
                        });

                        await this.ctx.WebSocket.CloseAsync(WebSocketCloseStatus.ProtocolError, message, CancellationToken.None);

                        return;
                    }
                }
                await this.Send(JObject.FromObject(new Protocol.Ping()));
            }

            public void ResetHeartbeatFailures() {
                this.heartbeatFailures = 0;
            }

            public async Task ProcessIncomingMessages() {
                var recieveBuffer = new byte[4096];
                var messageBuffer = new StringBuilder(4096);

                while (this.WebSocket.State == WebSocketState.Open && !this.manager.stopRequested) {
                    var result = await this.WebSocket.ReceiveAsync(new ArraySegment<byte>(recieveBuffer, 0, 4096), CancellationToken.None);

                    if (result.Count != 0) {
                        messageBuffer.Append(Encoding.UTF8.GetString(recieveBuffer, 0, result.Count));
                    }

                    if (result.EndOfMessage) {
                        if (messageBuffer.Length > 0) {
                            try {
                                var message = messageBuffer.ToString();
                                messageBuffer.Clear();

                                // JSON parse message
                                JObject data = null;
                                try {
                                    data = JObject.Parse(message);
                                } catch (JsonReaderException) {
                                    await this.Send(new Protocol.Error() {
                                        Code = Protocol.Error.Codes.InvalidRequest,
                                        Message = "Invalid JSON message",
                                    });
                                }

                                // Handle message
                                try {
                                    await this.TryHandleMessage(data);
                                } catch (Protocol.Error.Exception e) {
                                    await this.Send(e.Error);
                                    if (e.Error.Unrecoverable) {
                                        await this.ctx.WebSocket.CloseAsync(WebSocketCloseStatus.ProtocolError, message, CancellationToken.None);
                                    }
                                } catch (JsonSerializationException e) {
                                    string requestId = null;
                                    if (data.TryGetValue("requestId", out var requestIdToken) && requestIdToken.Type == JTokenType.String) {
                                        requestId = (requestIdToken as JValue).Value as string;
                                    }
                                    await this.Send(new Protocol.Error() {
                                        Code = Protocol.Error.Codes.InvalidRequest,
                                        Message = $"Failed to deserialize request type, invalid value at '{(e.Path.Length == 0 ? "<root>" : e.Path)}': {e.InnerException?.Message ?? e.Message}",
                                        RequestId = requestId,
                                        Unrecoverable = false,
                                    });
                                } catch (Exception) {
                                    string requestId = null;
                                    if (data.TryGetValue("requestId", out var requestIdToken) && requestIdToken.Type == JTokenType.String) {
                                        requestId = (requestIdToken as JValue).Value as string;
                                    }
                                    await this.Send(new Protocol.Error() {
                                        Code = Protocol.Error.Codes.ServerError,
                                        RequestId = requestId,
                                        Unrecoverable = false,
                                    });
                                    throw;
                                }
                            } catch (Exception e) {
                                Log.Error(e, $"Unexpected failure handling message");
                            }
                        }
                    }
                }
            }

            public async Task ProcessOutgoingMessages() {
                var recieveBuffer = new byte[4096];
                var messageBuffer = new StringBuilder(4096);

                while (this.WebSocket.State == WebSocketState.Open && !this.manager.stopRequested) {
                    var sendTasks = new List<Task>(10);
                    lock (this.messageQueue) {
                        for (int i = 0; i < 10 && this.messageQueue.Count > 0; i++) {
                            var entry = this.messageQueue.Dequeue();
                            var task = entry.PendingSendTask = this.WebSocket.SendAsync(entry.Buffer, entry.MessageType, entry.EndOfMessage, CancellationToken.None);
                            task.ContinueWith(t => entry.TaskCompletionSource.SetResult(true));
                            sendTasks.Add(task);
                        }
                    }

                    try {
                        await Task.WhenAll(sendTasks.ToArray());
                    } catch (Exception e) {
                        Log.Error(e, $"Unexpected failure sending message(s)");
                    }
                }
            }

            private async Task<bool> TryHandleMessage(JObject message) {
                JToken typeToken = null;
                if (!message.TryGetValue("type", out typeToken) || typeToken.Type != JTokenType.String) {
                    return false;
                }

                Type messageType = null;
                if (!Protocol.MessageTypes.TryGetValue(typeToken.ToString(), out messageType)) {
                    return false;
                }

                Log.Debug($"Handling message: {messageType}");

                Protocol.BaseMessage parsedMessage = message.ToObject(messageType) as Protocol.BaseMessage;
                parsedMessage.Connection = this;

                await parsedMessage.Handle();

                this.manager.OnConnectionMessage?.Invoke(this, parsedMessage);

                return true;
            }

            public Task Send(ArraySegment<byte> buffer, WebSocketMessageType messageType = WebSocketMessageType.Text, bool endOfMessage = true) {
                if (this.WebSocket.State != WebSocketState.Open) throw new InvalidOperationException("WebSocket not open!");

                var entry = new MessageQueueEntry {
                    Buffer = buffer,
                    MessageType = messageType,
                    EndOfMessage = endOfMessage,
                    TaskCompletionSource = new TaskCompletionSource<bool>(),
                };

                lock (this.messageQueue) {
                    this.messageQueue.Enqueue(entry);
                }

                return entry.TaskCompletionSource.Task;
            }

            public Task Send(JObject data) {
                var bytes = Encoding.UTF8.GetBytes(data.ToString());
                return this.Send(new ArraySegment<byte>(bytes));
            }

            public Task Send(Protocol.BaseMessage message) {
                return this.Send(JObject.FromObject(message));
            }
        }
    }
}
