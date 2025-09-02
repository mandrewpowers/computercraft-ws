
namespace ComputerCraft_WS {
    partial class InstancePanel {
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Pick a content path above...");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InstancePanel));
            this.groupSettings = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.instanceName = new System.Windows.Forms.TextBox();
            this.instancePassword = new System.Windows.Forms.TextBox();
            this.instanceShowPassword = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.actionsPanel = new System.Windows.Forms.Panel();
            this.groupContent = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.instancePathBrowse = new System.Windows.Forms.Button();
            this.instancePath = new System.Windows.Forms.TextBox();
            this.instanceContent = new System.Windows.Forms.TreeView();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.pathToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.nameToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.groupSettings.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupContent.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupSettings
            // 
            this.groupSettings.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupSettings.Controls.Add(this.tableLayoutPanel1);
            this.groupSettings.Location = new System.Drawing.Point(397, 3);
            this.groupSettings.Name = "groupSettings";
            this.groupSettings.Size = new System.Drawing.Size(200, 394);
            this.groupSettings.TabIndex = 3;
            this.groupSettings.TabStop = false;
            this.groupSettings.Text = "Instance Settings";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.actionsPanel, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(194, 375);
            this.tableLayoutPanel1.TabIndex = 6;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.instanceName);
            this.panel1.Controls.Add(this.instancePassword);
            this.panel1.Controls.Add(this.instanceShowPassword);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(188, 353);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Name:";
            // 
            // instanceName
            // 
            this.instanceName.Location = new System.Drawing.Point(62, 0);
            this.instanceName.Name = "instanceName";
            this.instanceName.Size = new System.Drawing.Size(126, 20);
            this.instanceName.TabIndex = 3;
            this.instanceName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.instanceName_KeyPress);
            // 
            // instancePassword
            // 
            this.instancePassword.Location = new System.Drawing.Point(62, 26);
            this.instancePassword.Name = "instancePassword";
            this.instancePassword.Size = new System.Drawing.Size(126, 20);
            this.instancePassword.TabIndex = 4;
            this.instancePassword.UseSystemPasswordChar = true;
            this.instancePassword.Enter += new System.EventHandler(this.instancePassword_Enter);
            this.instancePassword.Leave += new System.EventHandler(this.instancePassword_Leave);
            // 
            // instanceShowPassword
            // 
            this.instanceShowPassword.AutoSize = true;
            this.instanceShowPassword.Location = new System.Drawing.Point(132, 52);
            this.instanceShowPassword.Name = "instanceShowPassword";
            this.instanceShowPassword.Size = new System.Drawing.Size(53, 17);
            this.instanceShowPassword.TabIndex = 5;
            this.instanceShowPassword.Text = "Show";
            this.instanceShowPassword.ThreeState = true;
            this.instanceShowPassword.UseVisualStyleBackColor = true;
            this.instanceShowPassword.CheckStateChanged += new System.EventHandler(this.instanceShowPassword_CheckStateChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(0, 29);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Password:";
            // 
            // actionsPanel
            // 
            this.actionsPanel.AutoSize = true;
            this.actionsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.actionsPanel.BackColor = System.Drawing.SystemColors.Control;
            this.actionsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actionsPanel.Location = new System.Drawing.Point(3, 362);
            this.actionsPanel.MinimumSize = new System.Drawing.Size(0, 10);
            this.actionsPanel.Name = "actionsPanel";
            this.actionsPanel.Size = new System.Drawing.Size(188, 10);
            this.actionsPanel.TabIndex = 1;
            // 
            // groupContent
            // 
            this.groupContent.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupContent.Controls.Add(this.tableLayoutPanel3);
            this.groupContent.Location = new System.Drawing.Point(3, 3);
            this.groupContent.Name = "groupContent";
            this.groupContent.Size = new System.Drawing.Size(388, 394);
            this.groupContent.TabIndex = 2;
            this.groupContent.TabStop = false;
            this.groupContent.Text = "Instance Content";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.panel4, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.instanceContent, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(382, 375);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.instancePathBrowse);
            this.panel4.Controls.Add(this.instancePath);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(3, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(376, 29);
            this.panel4.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Content Path:";
            // 
            // instancePathBrowse
            // 
            this.instancePathBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.instancePathBrowse.Location = new System.Drawing.Point(298, 3);
            this.instancePathBrowse.Name = "instancePathBrowse";
            this.instancePathBrowse.Size = new System.Drawing.Size(75, 23);
            this.instancePathBrowse.TabIndex = 1;
            this.instancePathBrowse.Text = "Browse...";
            this.instancePathBrowse.UseVisualStyleBackColor = true;
            this.instancePathBrowse.Click += new System.EventHandler(this.instancePathBrowse_Click);
            // 
            // instancePath
            // 
            this.instancePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.instancePath.Location = new System.Drawing.Point(81, 5);
            this.instancePath.Name = "instancePath";
            this.instancePath.Size = new System.Drawing.Size(211, 20);
            this.instancePath.TabIndex = 0;
            this.instancePath.TextChanged += new System.EventHandler(this.instancePath_TextChanged);
            // 
            // instanceContent
            // 
            this.instanceContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.instanceContent.Location = new System.Drawing.Point(3, 38);
            this.instanceContent.Name = "instanceContent";
            treeNode1.ImageKey = "(default)";
            treeNode1.Name = "Node0";
            treeNode1.NodeFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode1.Text = "Pick a content path above...";
            this.instanceContent.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1});
            this.instanceContent.Size = new System.Drawing.Size(376, 334);
            this.instanceContent.TabIndex = 2;
            this.instanceContent.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.instanceContent_NodeMouseDoubleClick);
            // 
            // pathToolTip
            // 
            this.pathToolTip.ShowAlways = true;
            this.pathToolTip.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Error;
            this.pathToolTip.ToolTipTitle = "Validation error!";
            // 
            // nameToolTip
            // 
            this.nameToolTip.ShowAlways = true;
            this.nameToolTip.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Error;
            this.nameToolTip.ToolTipTitle = "Validation error!";
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "info");
            this.imageList1.Images.SetKeyName(1, "folder");
            this.imageList1.Images.SetKeyName(2, "folder_lazy");
            this.imageList1.Images.SetKeyName(3, "file");
            this.imageList1.Images.SetKeyName(4, "file_changed");
            this.imageList1.Images.SetKeyName(5, "file_created");
            this.imageList1.Images.SetKeyName(6, "file_deleted");
            this.imageList1.Images.SetKeyName(7, "file_renamed");
            // 
            // InstancePanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupSettings);
            this.Controls.Add(this.groupContent);
            this.Name = "InstancePanel";
            this.Size = new System.Drawing.Size(600, 400);
            this.groupSettings.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupContent.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupSettings;
        private System.Windows.Forms.CheckBox instanceShowPassword;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox instancePassword;
        private System.Windows.Forms.GroupBox groupContent;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button instancePathBrowse;
        private System.Windows.Forms.TextBox instancePath;
        private System.Windows.Forms.TreeView instanceContent;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.TextBox instanceName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolTip pathToolTip;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel actionsPanel;
        private System.Windows.Forms.ToolTip nameToolTip;
        private System.Windows.Forms.ImageList imageList1;
    }
}
