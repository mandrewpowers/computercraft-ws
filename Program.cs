using Serilog;
using Serilog.Events;
using System;
using System.Windows.Forms;
using Serilog.Core;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace ComputerCraft_WS {
    static class Program {
        private static string _VERSION = null;
        public static string Version {
            get {
                if (_VERSION == null) {
                    if (System.Diagnostics.Debugger.IsAttached) {
                        _VERSION = "dev";
                    } else {
                        if (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed) {
                            _VERSION = System.Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString();
                        } else {
                            _VERSION = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
                        }
                    }
                }
                return _VERSION;
            }
        }
        
        public static readonly IDictionary<LogEventLevel, string> LogLevelMap = new Dictionary<LogEventLevel, string> {
            { LogEventLevel.Verbose, "VERBOSE" },
            { LogEventLevel.Debug, "DEBUG" },
            { LogEventLevel.Information, "INFO" },
            { LogEventLevel.Warning, "WARN" },
            { LogEventLevel.Error, "ERROR" },
            { LogEventLevel.Fatal, "FATAL" },
        }.ToImmutableDictionary();

        internal class LogEventSink : ILogEventSink {
            public void Emit(LogEvent logEvent) {
                Program.OnLogEvent?.Invoke(null, logEvent);
            }
        }

        public static readonly ILogger Log = Serilog.Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .WriteTo.Console()
            .WriteTo.Sink(new LogEventSink())
            .CreateLogger();

        public static event EventHandler<LogEvent> OnLogEvent;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainWindow());
        }
    }
}
