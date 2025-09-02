using Serilog;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Net;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace ComputerCraft_WS {
    public partial class ConnectionManager {
        static readonly ILogger Log = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .Enrich.WithProperty("source", "websocket")
            .WriteTo.Logger(Serilog.Log.Logger)
            .CreateLogger();

        private HttpListener listener = null;
        private Thread recieveConnectionsThread = null;
        private HashSet<Connection> connections = new HashSet<Connection>();
        private bool stopRequested = false;

        public bool IsListening { get => this.listener?.IsListening ?? false; }
        public int ListeningPort { get => (this.listener?.IsListening ?? false) ? new Uri(this.listener.Prefixes.First()).Port : -1; }
        public ImmutableHashSet<Connection> Connections { get => this.connections.ToImmutableHashSet(); }

        public event EventHandler OnStart;
        public event EventHandler<Connection> OnConnectionOpened;
        public event EventHandler<Protocol.BaseMessage> OnConnectionMessage;
        public event EventHandler<Connection> OnConnectionClosed;
        public event EventHandler<HttpListenerContext> OnUnhandledRequest;
        public event EventHandler OnStop;

        public bool Start(short minPort = 8050, short maxPort = 8059) {
            if (this.IsListening || this.stopRequested) return false;

            for (short p = minPort; p <= maxPort; p++) {
                this.listener = new HttpListener();
                this.listener.Prefixes.Add($"http://localhost:{p}/");
                try {
                    this.listener.Start();
                    break;
                } catch (HttpListenerException e) {
                    Log.Debug($"Failed to listen on port: {p} ({e.ToString()})");
                }
            }

            if (!this.IsListening) {
                Log.Debug("Failed to start http listener!");
                return false;
            } else {
                Log.Debug($"Http listener started on port: {this.ListeningPort}");
            }

            this.recieveConnectionsThread = new Thread(this.ReceiveConnections) {
                IsBackground = true,
            };
            this.recieveConnectionsThread.Start();

            this.OnStart?.Invoke(this, EventArgs.Empty);

            return true;
        }

        public void Stop() {
            if (this.stopRequested) return;
            this.stopRequested = true;

            if (this.IsListening) {
                this.listener.Stop();

                this.recieveConnectionsThread.Join();

                this.listener.Close();
                this.listener = null;
            }

            Task.WaitAll(
                this.connections
                    .Select(conn => conn.WebSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None))
                    .ToArray()
            );
            this.connections.Clear();

            this.OnStop?.Invoke(this, EventArgs.Empty);

            this.stopRequested = false;
        }

        private void ReceiveConnections() {
            while (this.IsListening && !this.stopRequested) {
                try {
                    var ctx = this.listener.GetContext();
                    Task.Run(() => this.HandleConnection(ctx));
                } catch (ObjectDisposedException) {
                    // Should be the HttpListener being disposed
                    break;
                } catch (HttpListenerException e) {
                    if (e.ErrorCode == 995) {
                        // Should be the HttpListener being stopped
                        break;
                    }
                } catch (Exception e) {
                    Log.Fatal(e, "Unexpected error opening connection");
                    break;
                }
            }
        }

        private async Task HandleConnection(HttpListenerContext ctx) {
            try {
                if (!ctx.Request.IsWebSocketRequest) {
                    try {
                        this.OnUnhandledRequest?.Invoke(this, ctx);
                    } catch (Exception e) {
                        Log.Error(e, "Unexpected error passing on unhandled request");
                    }

                    ctx.Response.Close();

                    return;
                }

                Log.Information("New WebSocket connection!");

                var wsCtx = await ctx.AcceptWebSocketAsync(null);
                var connection = new Connection(this, wsCtx);

                lock (this.connections) {
                    this.connections.Add(connection);
                }

                this.OnConnectionOpened?.Invoke(this, connection);

                try {
                    await Task.WhenAll(
                        connection.ProcessIncomingMessages(),
                        connection.ProcessOutgoingMessages()
                    );
                } catch (WebSocketException e) {
                    Log.Error(e, "Error processing messages for connection");
                }

                await connection.Close();

                lock (this.connections) {
                    this.connections.Remove(connection);
                }

                this.OnConnectionClosed?.Invoke(this, connection);
            } catch (Exception e) {
                Log.Error(e, "Error handling connection");
            }
        }
    }
}
