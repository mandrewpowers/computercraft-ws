
namespace ComputerCraft_WS {
    partial class MainWindow {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWindow));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.appStartStop = new System.Windows.Forms.Button();
            this.appStartStopMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.localPort = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ngrokEnabled = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ngrokCopyUrl = new System.Windows.Forms.LinkLabel();
            this.ngrokStatusLabel = new System.Windows.Forms.Label();
            this.ngrokInstallLabel = new System.Windows.Forms.LinkLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.wsStatusLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.appLogsTab = new System.Windows.Forms.TabPage();
            this.appLogs = new System.Windows.Forms.ListView();
            this.appLogsHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.appLogsHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.appLogsHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.appLogsHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.monitorCodeTab = new System.Windows.Forms.TabPage();
            this.panel4 = new System.Windows.Forms.Panel();
            this.appMonitorCodeRevert = new System.Windows.Forms.Button();
            this.appMonitorInstallCmd = new System.Windows.Forms.LinkLabel();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.appMonitorCode = new FastColoredTextBoxNS.FastColoredTextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.appMonitorAbout = new System.Windows.Forms.RichTextBox();
            this.newInstanceTab = new System.Windows.Forms.TabPage();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.addInstancePanel = new ComputerCraft_WS.InstancePanel();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.appStartStopMenu.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.appLogsTab.SuspendLayout();
            this.monitorCodeTab.SuspendLayout();
            this.panel4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.appMonitorCode)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.newInstanceTab.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tabControl1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(794, 48);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Connection Status";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.Controls.Add(this.appStartStop, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel3, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(788, 29);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // appStartStop
            // 
            this.appStartStop.Location = new System.Drawing.Point(708, 3);
            this.appStartStop.Name = "appStartStop";
            this.appStartStop.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.appStartStop.Size = new System.Drawing.Size(75, 23);
            this.appStartStop.TabIndex = 2;
            this.appStartStop.Text = "Start...";
            this.appStartStop.UseVisualStyleBackColor = true;
            this.appStartStop.Paint += new System.Windows.Forms.PaintEventHandler(this.appStartStop_Paint);
            this.appStartStop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.appStartStop_MouseDown);
            // 
            // appStartStopMenu
            // 
            this.appStartStopMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.localPort,
            this.toolStripSeparator1,
            this.ngrokEnabled});
            this.appStartStopMenu.Name = "contextMenuStrip1";
            this.appStartStopMenu.Size = new System.Drawing.Size(172, 79);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(171, 22);
            this.toolStripMenuItem1.Text = "Local port:";
            // 
            // localPort
            // 
            this.localPort.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.localPort.MaxLength = 5;
            this.localPort.Name = "localPort";
            this.localPort.Size = new System.Drawing.Size(100, 23);
            this.localPort.Text = "8050";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(168, 6);
            // 
            // ngrokEnabled
            // 
            this.ngrokEnabled.Checked = true;
            this.ngrokEnabled.CheckOnClick = true;
            this.ngrokEnabled.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ngrokEnabled.Name = "ngrokEnabled";
            this.ngrokEnabled.Size = new System.Drawing.Size(171, 22);
            this.ngrokEnabled.Text = "Expose with ngrok";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.ngrokCopyUrl);
            this.panel1.Controls.Add(this.ngrokStatusLabel);
            this.panel1.Controls.Add(this.ngrokInstallLabel);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(229, 23);
            this.panel1.TabIndex = 4;
            // 
            // ngrokCopyUrl
            // 
            this.ngrokCopyUrl.AutoSize = true;
            this.ngrokCopyUrl.Location = new System.Drawing.Point(170, 5);
            this.ngrokCopyUrl.Name = "ngrokCopyUrl";
            this.ngrokCopyUrl.Size = new System.Drawing.Size(56, 13);
            this.ngrokCopyUrl.TabIndex = 0;
            this.ngrokCopyUrl.TabStop = true;
            this.ngrokCopyUrl.Text = "Copy URL";
            this.ngrokCopyUrl.Visible = false;
            this.ngrokCopyUrl.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ngrokCopyUrl_LinkClicked);
            // 
            // ngrokStatusLabel
            // 
            this.ngrokStatusLabel.AutoSize = true;
            this.ngrokStatusLabel.Location = new System.Drawing.Point(81, 5);
            this.ngrokStatusLabel.Name = "ngrokStatusLabel";
            this.ngrokStatusLabel.Size = new System.Drawing.Size(62, 13);
            this.ngrokStatusLabel.TabIndex = 0;
            this.ngrokStatusLabel.Text = "Not running";
            this.ngrokStatusLabel.Visible = false;
            // 
            // ngrokInstallLabel
            // 
            this.ngrokInstallLabel.AutoSize = true;
            this.ngrokInstallLabel.Location = new System.Drawing.Point(81, 5);
            this.ngrokInstallLabel.Name = "ngrokInstallLabel";
            this.ngrokInstallLabel.Size = new System.Drawing.Size(95, 13);
            this.ngrokInstallLabel.TabIndex = 0;
            this.ngrokInstallLabel.TabStop = true;
            this.ngrokInstallLabel.Text = "Install Ngrok Client";
            this.ngrokInstallLabel.Visible = false;
            this.ngrokInstallLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ngrokInstallLabel_LinkClicked);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label1.Location = new System.Drawing.Point(3, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ngrok Status:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.wsStatusLabel);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(238, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(229, 23);
            this.panel2.TabIndex = 5;
            // 
            // wsStatusLabel
            // 
            this.wsStatusLabel.AutoSize = true;
            this.wsStatusLabel.Location = new System.Drawing.Point(109, 5);
            this.wsStatusLabel.Name = "wsStatusLabel";
            this.wsStatusLabel.Size = new System.Drawing.Size(62, 13);
            this.wsStatusLabel.TabIndex = 1;
            this.wsStatusLabel.Text = "Not running";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label2.Location = new System.Drawing.Point(3, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "WebSocket Status:";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.statusLabel);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(473, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(229, 23);
            this.panel3.TabIndex = 6;
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.statusLabel.Location = new System.Drawing.Point(3, 5);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(99, 13);
            this.statusLabel.TabIndex = 0;
            this.statusLabel.Text = "Click Start to begin!";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.appLogsTab);
            this.tabControl1.Controls.Add(this.monitorCodeTab);
            this.tabControl1.Controls.Add(this.newInstanceTab);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.ImageList = this.imageList1;
            this.tabControl1.Location = new System.Drawing.Point(3, 57);
            this.tabControl1.Multiline = true;
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(794, 390);
            this.tabControl1.TabIndex = 3;
            // 
            // appLogsTab
            // 
            this.appLogsTab.Controls.Add(this.appLogs);
            this.appLogsTab.ImageKey = "report";
            this.appLogsTab.Location = new System.Drawing.Point(4, 23);
            this.appLogsTab.Name = "appLogsTab";
            this.appLogsTab.Padding = new System.Windows.Forms.Padding(3);
            this.appLogsTab.Size = new System.Drawing.Size(786, 363);
            this.appLogsTab.TabIndex = 2;
            this.appLogsTab.Text = "App Logs";
            this.appLogsTab.UseVisualStyleBackColor = true;
            // 
            // appLogs
            // 
            this.appLogs.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.appLogsHeader1,
            this.appLogsHeader2,
            this.appLogsHeader3,
            this.appLogsHeader4});
            this.appLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.appLogs.FullRowSelect = true;
            this.appLogs.HideSelection = false;
            this.appLogs.Location = new System.Drawing.Point(3, 3);
            this.appLogs.Name = "appLogs";
            this.appLogs.Size = new System.Drawing.Size(780, 357);
            this.appLogs.TabIndex = 4;
            this.appLogs.UseCompatibleStateImageBehavior = false;
            this.appLogs.View = System.Windows.Forms.View.Details;
            // 
            // appLogsHeader1
            // 
            this.appLogsHeader1.Text = "Timestamp";
            this.appLogsHeader1.Width = 90;
            // 
            // appLogsHeader2
            // 
            this.appLogsHeader2.Text = "Source";
            // 
            // appLogsHeader3
            // 
            this.appLogsHeader3.Text = "Level";
            // 
            // appLogsHeader4
            // 
            this.appLogsHeader4.Text = "Message";
            this.appLogsHeader4.Width = 300;
            // 
            // monitorCodeTab
            // 
            this.monitorCodeTab.Controls.Add(this.panel4);
            this.monitorCodeTab.Controls.Add(this.groupBox3);
            this.monitorCodeTab.Controls.Add(this.groupBox2);
            this.monitorCodeTab.ImageKey = "script_save";
            this.monitorCodeTab.Location = new System.Drawing.Point(4, 23);
            this.monitorCodeTab.Name = "monitorCodeTab";
            this.monitorCodeTab.Size = new System.Drawing.Size(786, 363);
            this.monitorCodeTab.TabIndex = 4;
            this.monitorCodeTab.Text = "In-game Monitor";
            this.monitorCodeTab.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel4.Controls.Add(this.appMonitorCodeRevert);
            this.panel4.Controls.Add(this.appMonitorInstallCmd);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Location = new System.Drawing.Point(209, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(574, 29);
            this.panel4.TabIndex = 4;
            // 
            // appMonitorCodeRevert
            // 
            this.appMonitorCodeRevert.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.appMonitorCodeRevert.Location = new System.Drawing.Point(446, 3);
            this.appMonitorCodeRevert.Name = "appMonitorCodeRevert";
            this.appMonitorCodeRevert.Size = new System.Drawing.Size(125, 23);
            this.appMonitorCodeRevert.TabIndex = 2;
            this.appMonitorCodeRevert.Text = "Revert to original";
            this.appMonitorCodeRevert.UseVisualStyleBackColor = true;
            this.appMonitorCodeRevert.Click += new System.EventHandler(this.appMonitorCodeRevert_Click);
            // 
            // appMonitorInstallCmd
            // 
            this.appMonitorInstallCmd.AutoSize = true;
            this.appMonitorInstallCmd.Location = new System.Drawing.Point(96, 8);
            this.appMonitorInstallCmd.Name = "appMonitorInstallCmd";
            this.appMonitorInstallCmd.Size = new System.Drawing.Size(109, 13);
            this.appMonitorInstallCmd.TabIndex = 1;
            this.appMonitorInstallCmd.TabStop = true;
            this.appMonitorInstallCmd.Text = "wget <url> ws-monitor";
            this.appMonitorInstallCmd.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.appMonitorInstallCmd_LinkClicked);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Install Command:";
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.appMonitorCode);
            this.groupBox3.Location = new System.Drawing.Point(209, 38);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(574, 322);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Program Code";
            // 
            // appMonitorCode
            // 
            this.appMonitorCode.AutoCompleteBracketsList = new char[] {
        '(',
        ')',
        '{',
        '}',
        '[',
        ']',
        '\"',
        '\"',
        '\'',
        '\''};
            this.appMonitorCode.AutoScrollMinSize = new System.Drawing.Size(158, 13);
            this.appMonitorCode.BackBrush = null;
            this.appMonitorCode.CharHeight = 13;
            this.appMonitorCode.CharWidth = 7;
            this.appMonitorCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.appMonitorCode.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.appMonitorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.appMonitorCode.Font = new System.Drawing.Font("Courier New", 9F);
            this.appMonitorCode.IsReplaceMode = false;
            this.appMonitorCode.Location = new System.Drawing.Point(3, 16);
            this.appMonitorCode.Name = "appMonitorCode";
            this.appMonitorCode.Paddings = new System.Windows.Forms.Padding(0);
            this.appMonitorCode.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.appMonitorCode.ServiceColors = ((FastColoredTextBoxNS.ServiceColors)(resources.GetObject("appMonitorCode.ServiceColors")));
            this.appMonitorCode.Size = new System.Drawing.Size(568, 303);
            this.appMonitorCode.TabIndex = 0;
            this.appMonitorCode.Text = "fastColoredTextBox1";
            this.appMonitorCode.Zoom = 100;
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox2.Controls.Add(this.appMonitorAbout);
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 357);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "About";
            // 
            // appMonitorAbout
            // 
            this.appMonitorAbout.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.appMonitorAbout.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.appMonitorAbout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.appMonitorAbout.Location = new System.Drawing.Point(3, 16);
            this.appMonitorAbout.Name = "appMonitorAbout";
            this.appMonitorAbout.ReadOnly = true;
            this.appMonitorAbout.Size = new System.Drawing.Size(194, 338);
            this.appMonitorAbout.TabIndex = 0;
            this.appMonitorAbout.Text = "";
            // 
            // newInstanceTab
            // 
            this.newInstanceTab.Controls.Add(this.addInstancePanel);
            this.newInstanceTab.ImageKey = "application_form_add";
            this.newInstanceTab.Location = new System.Drawing.Point(4, 23);
            this.newInstanceTab.Name = "newInstanceTab";
            this.newInstanceTab.Size = new System.Drawing.Size(786, 363);
            this.newInstanceTab.TabIndex = 3;
            this.newInstanceTab.Text = "Add Instance...";
            this.newInstanceTab.UseVisualStyleBackColor = true;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "report");
            this.imageList1.Images.SetKeyName(1, "script_save");
            this.imageList1.Images.SetKeyName(2, "application_form_add");
            this.imageList1.Images.SetKeyName(3, "server");
            this.imageList1.Images.SetKeyName(4, "server_connect");
            // 
            // addInstancePanel
            // 
            this.addInstancePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addInstancePanel.Location = new System.Drawing.Point(0, 0);
            this.addInstancePanel.Name = "addInstancePanel";
            this.addInstancePanel.Size = new System.Drawing.Size(786, 363);
            this.addInstancePanel.TabIndex = 5;
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainWindow";
            this.Text = "ComputerCraft WebSocket Monitor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.appStartStopMenu.ResumeLayout(false);
            this.appStartStopMenu.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.appLogsTab.ResumeLayout(false);
            this.monitorCodeTab.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.appMonitorCode)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.newInstanceTab.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button appStartStop;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label wsStatusLabel;
        private System.Windows.Forms.TabPage appLogsTab;
        private System.Windows.Forms.ListView appLogs;
        private System.Windows.Forms.ColumnHeader appLogsHeader1;
        private System.Windows.Forms.ColumnHeader appLogsHeader2;
        private System.Windows.Forms.ColumnHeader appLogsHeader3;
        private System.Windows.Forms.ColumnHeader appLogsHeader4;
        private System.Windows.Forms.TabPage newInstanceTab;
        private InstancePanel addInstancePanel;
        private System.Windows.Forms.Label ngrokStatusLabel;
        private System.Windows.Forms.LinkLabel ngrokCopyUrl;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.LinkLabel ngrokInstallLabel;
        private System.Windows.Forms.TabPage monitorCodeTab;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ContextMenuStrip appStartStopMenu;
        private FastColoredTextBoxNS.FastColoredTextBox appMonitorCode;
        private System.Windows.Forms.RichTextBox appMonitorAbout;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.LinkLabel appMonitorInstallCmd;
        private System.Windows.Forms.Button appMonitorCodeRevert;
        private System.Windows.Forms.ToolStripTextBox localPort;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem ngrokEnabled;
    }
}

