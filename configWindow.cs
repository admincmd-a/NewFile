using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NewFile__ {
	public partial class configWindow : Form {
		public configWindow() {
			InitializeComponent();
		}

		private void UninstallCheckBox_CheckedChanged(object sender, EventArgs e) {
			uninstallButton.Enabled = UninstallCheckBox.Checked;
		}

		private void button1_Click(object sender, EventArgs e) {

		}

		private void pictureBox1_Click(object sender, EventArgs e) {

		}
	}
}
