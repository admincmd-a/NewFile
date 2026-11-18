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
			comboBox1 = new ComboBox();
			notifyIcon1 = new NotifyIcon(components);
			label1 = new Label();
			okButton = new Button();
			cancelButton = new Button();
			SuspendLayout();
			// 
			// comboBox1
			// 
			comboBox1.FormattingEnabled = true;
			resources.ApplyResources(comboBox1, "comboBox1");
			comboBox1.Name = "comboBox1";
			// 
			// notifyIcon1
			// 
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
			// 
			// cancelButton
			// 
			resources.ApplyResources(cancelButton, "cancelButton");
			cancelButton.Name = "cancelButton";
			cancelButton.UseVisualStyleBackColor = true;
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
			Controls.Add(comboBox1);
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

		private ComboBox comboBox1;
		private NotifyIcon notifyIcon1;
		private Label label1;
		private Button okButton;
		private Button cancelButton;
	}
}
