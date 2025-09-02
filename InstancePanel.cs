using System;
using System.Linq;
using System.IO;
using System.Media;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Drawing;

namespace ComputerCraft_WS {
    public partial class InstancePanel : UserControl {
        public Instance Data { get; private set; }

        private TaskDeduplicator instanceContentUpdates = new TaskDeduplicator();

        public InstancePanel() {
            InitializeComponent();
            this.instanceContent.ImageList = this.imageList1;
        }

        public InstancePanel(Instance data) {
            InitializeComponent();
            this.instanceContent.ImageList = this.imageList1;

            if (data == null) return;

            this.Data = data;

            this.instanceName.Text = data.Name;
            this.instanceName.ReadOnly = true;

            this.instancePath.Text = data.RootPath;
            this.instancePath.ReadOnly = true;

            this.instancePassword.Text = data.Password;
            this.instancePassword.ReadOnly = true;

            this.TryUpdatePath(data.RootPath, 10);

            data.Changed += this.Data_Changed;
            data.Created += this.Data_Created;
            data.Deleted += this.Data_Deleted;
            data.Renamed += this.Data_Renamed;
        }

        private void Data_Changed(object sender, (FileSystemEventArgs eventArgs, SharpFileSystem.FileSystemPath path) e) {
            this.Invoke((MethodInvoker)delegate {
                var matchingNodes = this.instanceContent.Nodes.Find(e.eventArgs.FullPath, true);
                if (matchingNodes.Length != 1) return;

                var node = matchingNodes.First();
                node.ImageKey = "file_changed";
                this.instanceContentUpdates.QueueTask(node.Name, task => node.ImageKey = "file", TaskScheduler.FromCurrentSynchronizationContext());
            });
        }

        private void Data_Created(object sender, (FileSystemEventArgs eventArgs, SharpFileSystem.FileSystemPath path) e) {
            this.Invoke((MethodInvoker)delegate {
                var matchingParentNodes = this.instanceContent.Nodes.Find(Path.GetDirectoryName(e.eventArgs.FullPath), true);
                if (matchingParentNodes.Length != 1) return;

                var parentNode = matchingParentNodes.First();
                var node = new TreeNode(Path.GetFileName(e.eventArgs.FullPath)) {
                    Name = e.eventArgs.FullPath,
                    ImageIndex = parentNode.TreeView.ImageList.Images.IndexOfKey("file_created"),
                    SelectedImageIndex = parentNode.TreeView.ImageList.Images.IndexOfKey("file"),
                };
                parentNode.Nodes.Add(node);

                this.instanceContentUpdates.QueueTask(node.Name, task => node.ImageKey = "file", TaskScheduler.FromCurrentSynchronizationContext());
            });
        }

        private void Data_Deleted(object sender, (FileSystemEventArgs eventArgs, SharpFileSystem.FileSystemPath path) e) {
            this.Invoke((MethodInvoker)delegate {
                var matchingNodes = this.instanceContent.Nodes.Find(e.eventArgs.FullPath, true);
                if (matchingNodes.Length != 1) return;

                var node = matchingNodes.First();
                node.ImageKey = "file_deleted";
                this.instanceContentUpdates.QueueTask(node.Name, task => node.Remove(), TaskScheduler.FromCurrentSynchronizationContext());
            });
        }

        private void Data_Renamed(object sender, (RenamedEventArgs eventArgs, SharpFileSystem.FileSystemPath path) e) {
            this.Invoke((MethodInvoker)delegate {
                // Delete old
                var matchingOldNodes = this.instanceContent.Nodes.Find(e.eventArgs.OldFullPath, true);
                if (matchingOldNodes.Length != 1) return;

                var oldNode = matchingOldNodes.First();
                oldNode.ImageKey = "file_renamed";
                oldNode.ForeColor = SystemColors.GrayText;
                this.instanceContentUpdates.QueueTask(oldNode.Name, task => oldNode.Remove(), TaskScheduler.FromCurrentSynchronizationContext());

                // Create new
                var matchingParentNodes = this.instanceContent.Nodes.Find(Path.GetDirectoryName(e.eventArgs.FullPath), true);
                if (matchingParentNodes.Length != 1) return;

                var parentNode = matchingParentNodes.First();
                var newNode = new TreeNode(Path.GetFileName(e.eventArgs.FullPath)) {
                    Name = e.eventArgs.FullPath,
                    ImageIndex = parentNode.TreeView.ImageList.Images.IndexOfKey("file_renamed"),
                    SelectedImageIndex = parentNode.TreeView.ImageList.Images.IndexOfKey("file"),
                };
                parentNode.Nodes.Add(newNode);

                this.instanceContentUpdates.QueueTask(newNode.Name, task => newNode.ImageKey = "file", TaskScheduler.FromCurrentSynchronizationContext());
            });
        }

        public bool ValidateData(bool silentValidate = false) {
            var isValid = true;

            if (this.instancePath.Text == "") {
                this.pathToolTip.Show(
                    "Empty or invalid path!",
                    this.instancePath,
                    0,
                    this.instancePath.Size.Height + 1,
                    15000
                );
                isValid = false;
            } else {
                this.pathToolTip.Hide(this.instancePath);
            }

            if (this.instanceName.Text == "") {
                this.nameToolTip.Show(
                    "Empty or invalid name!\r\n(valid: a - z, A - Z, 0 - 9, _, -)",
                    this.instanceName,
                    0,
                    this.instanceName.Size.Height + 1,
                    15000);
                isValid = false;
            } else if (MainWindow.Instances.ContainsKey(this.instanceName.Text)) {
                this.nameToolTip.Show(
                    "Instance with name already exists!",
                    this.instanceName,
                    0,
                    this.instanceName.Size.Height + 1,
                    15000);
                isValid = false;
            } else {
                this.nameToolTip.Hide(this.instanceName);
            }

            if (!silentValidate && !isValid) {
                SystemSounds.Exclamation.Play();
            }

            return isValid;
        }

        public Instance CreateInstanceData(bool validate = true, bool silentValidate = false) {
            if (validate && !this.ValidateData(silentValidate)) return null;
            return new Instance() {
                Name = this.instanceName.Text,
                RootPath = this.instancePath.Text,
                Password = this.instancePassword.Text,
            };
        }

        public Button AddAction(string text, EventHandler onClick = null) {
            var button = new Button() {
                Parent = this.actionsPanel,
                Dock = DockStyle.Bottom,
                Text = text,
            };

            if (onClick != null) {
                button.Click += onClick;
            }

            return button;
        }

        private void instancePathBrowse_Click(object sender, EventArgs e) {
            this.folderBrowserDialog1.SelectedPath = this.instancePath.Text;

            var result = this.folderBrowserDialog1.ShowDialog();
            if (result == DialogResult.OK) {
                var path = this.instancePath.Text = folderBrowserDialog1.SelectedPath;
                this.TryUpdatePath(path);
            }
        }

        private void instancePath_TextChanged(object sender, EventArgs e) {
            this.TryUpdatePath(this.instancePath.Text);
        }

        private bool TryUpdatePath(string path, int maxDepth = 3) {
            try {
                var directoryInfo = new DirectoryInfo(path);
                this.UpdateTreeView(this.instanceContent, directoryInfo, maxDepth);
                return true;
            } catch (ArgumentException) {
                return false;
            }
        }

        // Thanks https://stackoverflow.com/questions/6239544/populate-treeview-with-file-system-directory-structure
        private void UpdateTreeView(TreeView treeView, DirectoryInfo directoryInfo, int maxDepth = 3) {
            treeView.Nodes.Clear();
            if (!directoryInfo.Exists) return;

            treeView.Nodes.Add(CreateDirectoryNode(directoryInfo, maxDepth));
            treeView.ExpandAll();
        }

        private static TreeNode CreateDirectoryNode(DirectoryInfo directoryInfo, int maxDepth = 3) {
            var directoryNode = new TreeNode(directoryInfo.Name) { Name = directoryInfo.FullName };

            if (maxDepth == 0) {
                directoryNode.ImageKey = "folder_lazy";
                directoryNode.SelectedImageKey = "folder_lazy";
                directoryNode.Tag = directoryInfo;
                return directoryNode;
            }

            return UpdateDirectoryNode(directoryNode, directoryInfo, maxDepth);
        }

        private static TreeNode UpdateDirectoryNode(TreeNode directoryNode, DirectoryInfo directoryInfo, int maxDepth = 3) {
            directoryNode.ImageKey = "folder";
            directoryNode.SelectedImageKey = "folder";
            directoryNode.Tag = null;

            try {
                var directories = directoryInfo.GetDirectories();
                var files = directoryInfo.GetFiles();

                foreach (var directory in directories) {
                    directoryNode.Nodes.Add(CreateDirectoryNode(directory, maxDepth - 1));
                }

                foreach (var file in files) {
                    directoryNode.Nodes.Add(new TreeNode(file.Name) { Name = file.FullName, ImageKey = "file", SelectedImageKey = "file" });
                }
            } catch (UnauthorizedAccessException) { }

            return directoryNode;
        }

        private void instanceContent_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e) {
            if (e.Node.Tag != null && e.Node.Tag is DirectoryInfo) {
                var directoryInfo = e.Node.Tag as DirectoryInfo;
                UpdateDirectoryNode(e.Node, directoryInfo);
                e.Node.ExpandAll();
            }
        }

        private void instanceShowPassword_CheckStateChanged(object sender, EventArgs e) {
            switch (this.instanceShowPassword.CheckState) {
                case CheckState.Checked:
                    this.instancePassword.UseSystemPasswordChar = false;
                    break;
                case CheckState.Unchecked:
                    this.instancePassword.UseSystemPasswordChar = true;
                    break;
                case CheckState.Indeterminate:
                    this.instancePassword.UseSystemPasswordChar = !this.instancePassword.Focused;
                    break;
            }
        }

        private void instancePassword_Enter(object sender, EventArgs e) {
            if (this.instanceShowPassword.CheckState != CheckState.Indeterminate) return;
            this.instancePassword.UseSystemPasswordChar = false;
        }

        private void instancePassword_Leave(object sender, EventArgs e) {
            if (this.instanceShowPassword.CheckState != CheckState.Indeterminate) return;
            this.instancePassword.UseSystemPasswordChar = true;
        }

        private void instanceName_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '-' && e.KeyChar != '_') {
                SystemSounds.Beep.Play();
                e.Handled = true;
            }
        }
    }
}
