using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Net.Http;
using Serilog;
using System.Windows.Forms;

namespace ComputerCraft_WS {
    public partial class NgrokClient : IDisposable {
        static readonly ILogger Log = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .Enrich.WithProperty("source", "ngrok")
            .WriteTo.Logger(Serilog.Log.Logger)
            .CreateLogger();

        private Process process = null;

        private Thread standardOutputThread = null;
        private Thread standardErrorThread = null;

        private string clientAddress = null;
        private HttpClient httpClient = null;

        public bool IsRunning {
            get { return this.process != null && !this.process.HasExited; }
        }
        public bool IsReady {
            get { return this.IsRunning && this.clientAddress != null; }
        }

        public event EventHandler ProcessStarted;
        public event EventHandler Ready;
        public event EventHandler<int> ProcessExited;

        public event EventHandler<(string, JObject)> StandardOutput;
        public event EventHandler<(string, JObject)> StandardError;

        public static string GetPath() {
            return Win32.GetFullPathFromWindows("ngrok.exe", new string[] { Application.StartupPath });
        }

        public async Task Start() {
            // Start ngrok process
            var process = this.process = new Process() {
                StartInfo = {
                    FileName = GetPath(),
                    Arguments = "start --none --log stdout --log-format json",
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                },
                EnableRaisingEvents = true,
            };

            process.Exited += OnExit;

            process.Start();
            ChildProcessTracker.AddProcess(process);

            this.ProcessStarted?.Invoke(this, EventArgs.Empty);

            // Start log read threads
            this.standardOutputThread = new Thread(() => {
                this.ProcessLogReader(process.StandardOutput, (object sender, (string logLine, JObject logEntry) e) => {
                    Log.Information(e.logLine);
                    this.StandardOutput?.Invoke(sender, e);
                });
            }) { IsBackground = true };
            this.standardOutputThread.Start();

            this.standardErrorThread = new Thread(() => {
                this.ProcessLogReader(process.StandardError, (object sender, (string logLine, JObject logEntry) e) => {
                    Log.Error(e.logLine);
                    this.StandardError?.Invoke(sender, e);
                });
            }) { IsBackground = true };
            this.standardErrorThread.Start();

            // Wait for address
            var address = this.clientAddress = await this.WaitForServiceAddress(5000);
            if (address == null) {
                if (!process.HasExited) {
                    process.Kill();
                    process.WaitForExit();
                }
                return;
            }

            this.httpClient = new HttpClient() {
                BaseAddress = new Uri($"http://{address}/api/"),
            };

            // Done
            this.Ready?.Invoke(this, EventArgs.Empty);
        }

        private async Task<string> WaitForServiceAddress(int timeoutMs) {
            var task = this.WaitForServiceAddress();
            if (await Task.WhenAny(task, Task.Delay(timeoutMs)) == task) {
                return task.Result;
            } else {
                return null;
            }
        }

        private async Task<string> WaitForServiceAddress() {
            var deferred = new TaskCompletionSource<string>();
            EventHandler<(string, JObject)> handler = (object sender, (string logLine, JObject logEntry) e) => {
                var obj = e.logEntry.GetValue("obj");
                if (obj != null && obj.Type == JTokenType.String && obj.ToObject<string>() == "web" && e.logEntry.ContainsKey("addr")) {
                    deferred.TrySetResult(e.logEntry.GetValue("addr").ToObject<string>());
                }
            };

            this.StandardOutput += handler;

            try {
                return await deferred.Task;
            } finally {
                this.StandardOutput -= handler;
            }
        }

        private void ProcessLogReader(StreamReader streamReader, EventHandler<(string, JObject)> eventHandler) {
            try {
                while (!this.process.HasExited) {
                    // Read log line
                    var logLine = streamReader.ReadLine();
                    if (logLine == null) break;

                    // Convert to JObject and emit
                    JObject logEntry = null;
                    try {
                        logEntry = JObject.Parse(logLine);
                    } catch {
                    } finally {
                        eventHandler.Invoke(this, (logLine, logEntry));
                    }
                }
            } catch (ThreadAbortException) {
                Log.Error("Ngrok log reader thread aborted!");
            }
        }

        private void OnExit(object sender, EventArgs e) {
            this.ProcessExited?.Invoke(this, this.process.ExitCode);
        }

        public async Task Stop() {
            if (this.process != null && !this.process.HasExited) {
                try {
                    this.process.Kill();
                    await this.process.WaitForExitAsync();
                } catch (Exception err) {
                    Log.Error($"Error ocurred killing ngrok: {err}");
                }
            }

            if (this.standardOutputThread != null && this.standardOutputThread.IsAlive && !this.standardOutputThread.Join(3000)) {
                this.standardOutputThread.Abort();
            }

            if (this.standardErrorThread != null && this.standardErrorThread.IsAlive && !this.standardErrorThread.Join(3000)) {
                this.standardErrorThread.Abort();
            }

            this.httpClient?.Dispose();
            this.httpClient = null;
        }

        public void Dispose() {
            Task.WaitAll(this.Stop());

            this.process?.Dispose();
            this.process = null;

            this.httpClient?.Dispose();
            this.httpClient = null;
        }
    }
}
