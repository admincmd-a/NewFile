namespace NewFile__ {
	partial class newFile {
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
			components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(newFile));
			fileNameComboBox = new ComboBox();
			notifyIcon1 = new NotifyIcon(components);
			label1 = new Label();
			okButton = new Button();
			cancelButton = new Button();
			SuspendLayout();
			// 
			// fileNameComboBox
			// 
			fileNameComboBox.DisplayMember = "s";
			fileNameComboBox.FormattingEnabled = true;
			resources.ApplyResources(fileNameComboBox, "fileNameComboBox");
			fileNameComboBox.Name = "fileNameComboBox";
			fileNameComboBox.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
			fileNameComboBox.TextChanged += fileNameComboBox_TextChanged;
			// 
			// notifyIcon1
			// 
			notifyIcon1.BalloonTipIcon = ToolTipIcon.Error;
			resources.ApplyResources(notifyIcon1, "notifyIcon1");
			// 
			// label1
			// 
			resources.ApplyResources(label1, "label1");
			label1.Name = "label1";
			// 
			// okButton
			// 
			resources.ApplyResources(okButton, "okButton");
			okButton.Name = "okButton";
			okButton.UseVisualStyleBackColor = true;
			okButton.Click += okButton_Click;
			// 
			// cancelButton
			// 
			resources.ApplyResources(cancelButton, "cancelButton");
			cancelButton.Name = "cancelButton";
			cancelButton.UseVisualStyleBackColor = true;
			cancelButton.Click += cancelButton_Click;
			// 
			// newFile
			// 
			AcceptButton = okButton;
			resources.ApplyResources(this, "$this");
			AutoScaleMode = AutoScaleMode.Font;
			CancelButton = cancelButton;
			Controls.Add(cancelButton);
			Controls.Add(okButton);
			Controls.Add(label1);
			Controls.Add(fileNameComboBox);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			HelpButton = true;
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "newFile";
			ShowInTaskbar = false;
			TopMost = true;
			Load += newFile_Load;
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private ComboBox fileNameComboBox;
		private NotifyIcon notifyIcon1;
		private Label label1;
		private Button okButton;
		private Button cancelButton;
	}
}
