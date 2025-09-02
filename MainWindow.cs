using Serilog;
using Serilog.Events;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.IO;
using System.Collections.Immutable;
using System.Reflection;

namespace ComputerCraft_WS {
    public partial class MainWindow : Form {
        static readonly ILogger Log = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .Enrich.WithProperty("source", "app")
            .WriteTo.Logger(Serilog.Log.Logger)
            .CreateLogger();

        private ConnectionManager webSocketManager = new ConnectionManager();

        private bool ngrokInstalled = false;
        private NgrokClient ngrokClient = new NgrokClient();
        private NgrokClient.Protocol.Tunnel ngrokTunnel = null;

        private static IDictionary<string, Instance> _instances = new Dictionary<string, Instance>();
        public static IDictionary<string, Instance> Instances { get => _instances.ToImmutableDictionary(); }

        public MainWindow() {
            InitializeComponent();

            this.localPort.TextBox.KeyPress += localPort_KeyPress;
            this.localPort.TextBox.LostFocus += localPort_LostFocus;

            this.ngrokClient.ProcessStarted += NgrokClient_ProcessStarted;
            this.ngrokClient.Ready += NgrokClient_Ready;
            this.ngrokClient.ProcessExited += NgrokClient_ProcessExited;

            this.webSocketManager.OnStart += WebSocketManager_OnStart;
            this.webSocketManager.OnStop += WebSocketManager_OnStop;
            this.webSocketManager.OnConnectionOpened += WebSocketManager_OnConnectionOpen;
            this.webSocketManager.OnConnectionClosed += WebSocketManager_OnConnectionClosed;
            this.webSocketManager.OnUnhandledRequest += WebSocketManager_OnUnhandledRequest;

            Program.OnLogEvent += Program_OnLogEvent;

            this.appMonitorAbout.Rtf = @"{\rtf1\ansi\ansicpg1252\deff0\nouicompat\deflang1033{\fonttbl{\f0\fnil\fcharset0 Calibri;}}
{\*\generator Riched20 10.0.19041}\viewkind4\uc1 
\pard\sa200\sl276\slmult1\i\f0\fs20\lang9 Note\i0 : Work in progress!\par
This is the main monitoring program that will connect to an instance of ComputerCraft-WS.\par
}
";
            this.appMonitorAbout.BackColor = SystemColors.Window;

            this.addInstancePanel.AddAction("Create", (sender, e) => {
                var instance = this.addInstancePanel.CreateInstanceData();
                if (instance == null) return;

                this.AddTab(instance, true);

                _instances.Add(instance.Name, instance);
                this.SaveSettings();
            });

            this.LoadSettings();

            if (ngrokInstalled = (NgrokClient.GetPath() != null)) {
                this.ngrokStatusLabel.Visible = true;
            } else {
                this.ngrokInstallLabel.Visible = true;
            }
        }

        private void AddTab(Instance instance, bool switchTo = false) {
            var tabPage = new TabPage(instance.Name) {
                ImageIndex = 3,
            };

            var panel = new InstancePanel(instance) {
                Parent = tabPage,
                Dock = DockStyle.Fill,
            };

            panel.AddAction("Delete Instance", (sender, e) => {
                var result = MessageBox.Show(panel, "Delete instance?", $"Are you sure you want to delete '{instance.Name}'?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (result != DialogResult.Yes) return;

                // Remove from instances
                _instances.Remove(instance.Name);

                // Remove tab
                var index = this.tabControl1.TabPages.IndexOf(tabPage);
                this.tabControl1.TabPages.Remove(tabPage);
                this.tabControl1.SelectedIndex = Math.Min(this.tabControl1.TabCount - 1, index);
                tabPage.Dispose();

                // Tell clients
                List<Task> sendTasks = new List<Task>();
                foreach (var connection in instance.Connections.Keys) {
                    sendTasks.Add(connection.Send(new ConnectionManager.Protocol.UnsubscribeRequest.UnsubscribeResponse() {
                        Instance = instance.Name,
                        Deleted = true,
                    }));
                }
                Task.WaitAll(sendTasks.ToArray());

                // Dispose instance
                instance.StopWatching();
                instance.Dispose();
            });

            this.tabControl1.TabPages.Add(tabPage);
            this.tabControl1.SelectedTab = tabPage;

            instance.StartWatching();
        }

        private string ReadResource(string name) {
            var fullyQualifiedName = name.StartsWith("ComputerCraft_WS.") ? name : $"ComputerCraft_WS.{name}";
            try {
                var assembly = Assembly.GetExecutingAssembly();
                using (var stream = new StreamReader(assembly.GetManifestResourceStream(fullyQualifiedName))) {
                    return stream.ReadToEnd();
                }
            } catch (Exception e) {
                Log.Error(e, $"Unable to load {fullyQualifiedName} resource!");
            }
            return null;
        }

        private void LoadSettings() {
            // Check last version in settings
            if (Properties.Settings.Default.LastVersion.Length == 0) {
                // Try to upgrade from last version
                Properties.Settings.Default.Upgrade();
                Properties.Settings.Default.LastVersion = Program.Version;
                Properties.Settings.Default.Save();
            }

            // Read in the rest
            this.ngrokEnabled.CheckedChanged -= this.ngrokEnabled_CheckedChanged;
            this.ngrokEnabled.Checked = Properties.Settings.Default.UseNgrok;
            this.ngrokEnabled.CheckedChanged += this.ngrokEnabled_CheckedChanged;

            if (Properties.Settings.Default.Instances?.Length > 0) {
                var stringReader = new StringReader(Properties.Settings.Default.Instances);
                var serializer = new XmlSerializer(typeof(Instance[]));
                Instance[] instances = (Instance[])serializer.Deserialize(stringReader);

                _instances = instances.ToDictionary(instance => instance.Name);

                foreach (Instance instance in _instances.Values) {
                    this.AddTab(instance);
                }
            }

            var monitorCode = Properties.Settings.Default.MonitorCode;
            if (monitorCode.Trim().Length == 0) {
                monitorCode = this.ReadResource("ws-monitor.lua");
            }
            this.appMonitorCode.Text = monitorCode;

            this.localPort.Text = Properties.Settings.Default.LocalPort.ToString();
        }

        private void SaveSettings() {
            // Serialize instance information somehow
            var stringWriter = new StringWriter();
            var serializer = new XmlSerializer(typeof(Instance[]));
            serializer.Serialize(stringWriter, _instances.Values.ToArray());

            // Save everything
            Properties.Settings.Default.UseNgrok = this.ngrokEnabled.Checked;
            Properties.Settings.Default.Instances = stringWriter.GetStringBuilder().ToString();
            Properties.Settings.Default.MonitorCode = this.appMonitorCode.Text;
            Properties.Settings.Default.LocalPort = short.Parse(this.localPort.Text);
            Properties.Settings.Default.Save();
        }

        private void AddLogItem(string source, LogEventLevel level, string message) {
            this.Invoke((MethodInvoker)delegate {
                this.appLogs.Items.Add(new ListViewItem(new[] { DateTime.Now.ToString("T"), source, Program.LogLevelMap[level], message }));
                this.appLogs.AutoResizeColumn(this.appLogsHeader4.Index, ColumnHeaderAutoResizeStyle.ColumnContent);
            });
        }

        private void Program_OnLogEvent(object sender, Serilog.Events.LogEvent e) {
            // TODO: Configurable
            if (e.Level <= LogEventLevel.Debug) {
                return;
            }

            var source = "unknown";
            if (e.Properties.TryGetValue("source", out var property)) {
                source = (property as ScalarValue).Value as string;
            }
            this.AddLogItem(source, e.Level, e.RenderMessage());
         }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e) {
            this.webSocketManager.Stop();
            Task.WaitAll(this.ngrokClient.Stop());
            this.SaveSettings();
        }

        private void ngrokInstallLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            this.ngrokInstallLabel.LinkVisited = true;
            System.Diagnostics.Process.Start("https://ngrok.com/download");
        }

        private void appStartStop_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                if (e.X < (this.appStartStop.ClientRectangle.Width - 20)) {
                    this.appStartStop_CustomClick(sender, EventArgs.Empty);
                } else {
                    this.appStartStopMenu.Enabled = !this.webSocketManager.IsListening;
                    this.appStartStopMenu.Show(this.appStartStop, new Point(0, this.appStartStop.Height));
                }
            } else if (e.Button == MouseButtons.Right) {
                this.appStartStopMenu.Enabled = !this.webSocketManager.IsListening;
                this.appStartStopMenu.Show(this.appStartStop, new Point(0, this.appStartStop.Height));
            }
        }

        private async void appStartStop_CustomClick(object sender, EventArgs e) {
            this.appStartStop.Enabled = false;

            if (!this.webSocketManager.IsListening) {
                Log.Information("Starting web server...");
                short port = short.Parse(localPort.Text);
                if (!this.webSocketManager.Start(port, port)) {
                    Log.Information("Failed to start web server!");
                    this.appStartStop.Enabled = true;
                    return;
                }
                Log.Information($"Web server listening on port {this.webSocketManager.ListeningPort}");

                if (ngrokInstalled && this.ngrokEnabled.Checked) {
                    Log.Information("Starting ngrok agent...");
                    try {
                        await ngrokClient.Start();
                        await Task.Delay(1000);

                        this.ngrokTunnel = await ngrokClient.StartTunnel(new NgrokClient.Protocol.HttpTunnelConfig() {
                            Name = Application.ProductName,
                            Addr = this.webSocketManager.ListeningPort.ToString(),
                            HostHeader = "rewrite",
                        });

                        this.ngrokStatusLabel.ForeColor = SystemColors.ControlText;
                        this.ngrokStatusLabel.Text = "Tunnel open";
                        this.ngrokCopyUrl.Visible = true;

                        var uriBuilder = new UriBuilder(this.ngrokTunnel.PublicUrl) {
                            Scheme = "https",
                        };
                        this.appMonitorInstallCmd.Text = $"wget {uriBuilder.ToString()} ws-monitor";
                    } catch (Exception exception) {
                        if (ngrokClient.IsRunning) await ngrokClient.Stop();
                        this.ngrokStatusLabel.Text = "Failed to start!";
                        this.ngrokStatusLabel.ForeColor = Color.IndianRed;
                        Log.Error(exception, "Failed to start ngrok agent and create a tunnel!");
                    }
                } else if (!this.ngrokEnabled.Checked) {
                    this.ngrokStatusLabel.ForeColor = SystemColors.GrayText;
                    this.ngrokStatusLabel.Text = "Skipped";
                } else if (!ngrokInstalled) {
                    this.ngrokStatusLabel.ForeColor = SystemColors.GrayText;
                    this.ngrokStatusLabel.Text = "Not installed";
                }

                this.appStartStop.Enabled = true;
                this.appStartStop.Text = "Stop";
            } else {
                if (this.ngrokClient.IsRunning) {
                    Log.Information("Stopping ngrok...");
                    await this.ngrokClient.Stop();
                } else {
                    this.NgrokClient_ProcessExited(this, 0);
                }

                Log.Information("Stopping web server...");
                this.webSocketManager.Stop();

                this.appStartStop.Enabled = true;
                this.appStartStop.Text = "Start...";
            }
        }

        private void WebSocketManager_OnStart(object sender, EventArgs e) {
            this.Invoke((MethodInvoker)delegate {
                this.wsStatusLabel.Text = "Running";

                this.statusLabel.ForeColor = SystemColors.ControlText;
                this.statusLabel.Text = "Awaiting connections...";
            });
        }
        private void WebSocketManager_OnConnectionOpen(object sender, ConnectionManager.Connection connection) {
            this.Invoke((MethodInvoker)delegate {
                this.wsStatusLabel.Text = $"{this.webSocketManager.Connections.Count} connection(s)";
            });
        }

        private void WebSocketManager_OnConnectionClosed(object sender, ConnectionManager.Connection connection) {
            foreach (var instance in _instances.Values) {
                instance.Connections.TryRemove(connection, out _);
            }

            this.Invoke((MethodInvoker)delegate {
                this.wsStatusLabel.Text = $"{this.webSocketManager.Connections.Count} connection(s)";
            });
        }

        private void WebSocketManager_OnUnhandledRequest(object sender, System.Net.HttpListenerContext ctx) {
            if (ctx.Request.Url.AbsolutePath != "/") {
                ctx.Response.StatusCode = 404;
                ctx.Response.Close();
                return;
            }

            using (var writer = new StreamWriter(ctx.Response.OutputStream)) {
                writer.Write(this.appMonitorCode.Text);
            }

            ctx.Response.StatusCode = 200;
            ctx.Response.Close();
        }

        private void WebSocketManager_OnStop(object sender, EventArgs e) {
            this.Invoke((MethodInvoker)delegate {
                this.wsStatusLabel.Text = "Not running";

                this.statusLabel.ForeColor = SystemColors.GrayText;
                this.statusLabel.Text = "Click Start to begin!";
            });
        }

        private void NgrokClient_ProcessStarted(object sender, EventArgs e) {
            this.Invoke((MethodInvoker)delegate {
                this.ngrokStatusLabel.ForeColor = SystemColors.ControlText;
                this.ngrokStatusLabel.Text = "Starting...";
            });
        }

        private void NgrokClient_Ready(object sender, EventArgs e) {
            this.Invoke((MethodInvoker)delegate {
                this.ngrokStatusLabel.ForeColor = SystemColors.ControlText;
                this.ngrokStatusLabel.Text = "Running";
            });
        }

        private void NgrokClient_ProcessExited(object sender, int exitCode) {
            this.Invoke((MethodInvoker)delegate {
                this.ngrokStatusLabel.ForeColor = exitCode <= 0 ? SystemColors.ControlText : Color.IndianRed;
                this.ngrokStatusLabel.Text = exitCode <= 0 ? "Not running" : $"Failed to start! (exit code: {exitCode})";
                this.ngrokCopyUrl.Visible = false;
                this.appMonitorInstallCmd.Text = "wget <url> ws-monitor";
            });
        }

        private void ngrokCopyUrl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            if (this.ngrokClient.IsReady && this.ngrokTunnel != null) {
                var uriBuilder = new UriBuilder(this.ngrokTunnel.PublicUrl) {
                    Scheme = "wss",
                };

                Clipboard.SetText(uriBuilder.ToString(), TextDataFormat.Text);
                this.toolTip1.Show("Copied!", this.ngrokCopyUrl, 0, this.ngrokCopyUrl.Size.Height + 1, 3000);
            }
        }

        private void ngrokEnabled_CheckedChanged(object sender, EventArgs e) {
            this.SaveSettings();
        }
        private void appMonitorInstallCmd_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            if (!this.ngrokClient.IsReady || this.ngrokTunnel == null) {
                return;
            }

            var uriBuilder = new UriBuilder(this.ngrokTunnel.PublicUrl) {
                Scheme = "https",
            };

            Clipboard.SetText($"wget {uriBuilder.ToString()} ws-monitor", TextDataFormat.Text);
            this.toolTip1.Show("Copied!", this.appMonitorInstallCmd, 0, this.appMonitorInstallCmd.Size.Height + 1, 3000);
        }

        private void appMonitorCodeRevert_Click(object sender, EventArgs e) {
            var result = MessageBox.Show(this.appMonitorCodeRevert, "Revert monitor code?", $"If the monitor code has been customized it will be lost!\n\rAre you sure?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes) return;
            this.appMonitorCode.Text = this.ReadResource("ws-monitor.lua");
        }

        private void appStartStop_Paint(object sender, PaintEventArgs e) {
            // Adapted from: https://stackoverflow.com/questions/10803184/windows-forms-button-with-drop-down-menu

            // Draw the arrow glyph on the right side of the button
            int arrowX = this.appStartStop.ClientRectangle.Width - 14;
            int arrowY = this.appStartStop.ClientRectangle.Height / 2 - 1;

            var arrowBrush = this.appStartStop.Enabled ? SystemBrushes.ControlText : SystemBrushes.ButtonShadow;
            var arrows = new[] { new Point(arrowX, arrowY), new Point(arrowX + 7, arrowY), new Point(arrowX + 3, arrowY + 4) };
            e.Graphics.FillPolygon(arrowBrush, arrows);

            // Draw a dashed separator on the left of the arrow
            int lineX = this.appStartStop.ClientRectangle.Width - 20;
            int lineYFrom = arrowY - 4;
            int lineYTo = arrowY + 8;
            using (var separatorPen = new Pen(Brushes.DarkGray) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot }) {
                e.Graphics.DrawLine(separatorPen, lineX, lineYFrom, lineX, lineYTo);
            }
        }

        private void localPort_KeyPress(object sender, KeyPressEventArgs e) {
            e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
        }

        private void localPort_LostFocus(object sender, EventArgs e) {
            short parsedPort;
            if (!short.TryParse(this.localPort.TextBox.Text, out parsedPort)) {
                this.localPort.TextBox.Text = "8050";
            }
        }
    }
}
