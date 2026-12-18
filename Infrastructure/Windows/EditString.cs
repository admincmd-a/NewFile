using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NewFile__.Infrastructure.Windows {
	public sealed partial class EditString : Form {
		public string EditedValue => textBox.Text;
		internal string DefValue = string.Empty;

		#region 窗口变化时参数
		/// <summary>文本框右距窗口右边框</summary>
		internal int textBoxRight = 16;
		/// <summary>
		/// 按钮的右距窗口右边框
		/// </summary>
		internal int cancelButtonRight = 16;
		/// <summary>
		/// 两个按钮之间的间距
		/// </summary>
		internal int okButton_cancelButtonSpac = 16;

		#endregion

		/// <summary>
		/// 编辑字符串窗口，返回值
		/// </summary>
		public enum EditStringResult {
			/// <summary>
			/// 用户单击了确定按钮
			/// </summary>
			OK,
			/// <summary>
			/// 用户取消了操作
			/// </summary>
			Cancel,
			//Exception,
			//Unknown
		}

		/// <summary>
		/// 编辑字符串窗口，额外功能枚举
		/// <seealso cref="EditStringWindowDlg(string, string, string, string, ref string, EditStringEnable, IWin32Window)"/>
		/// </summary>
		public enum EditStringEnable {
			/// <summary>
			/// 只读
			/// </summary>
			OnlyRead,
			/// <summary>
			/// 使用默认值按钮
			/// </summary>
			DefaultValue,
			/// <summary>
			/// 不使用额外功能
			/// </summary>
			None
		}

		public EditString(
			string title,
			string context,
			string Value,
			string defValue,
			string onlyReadMessage,
			EditStringEnable enable
		) {
			InitializeComponent();

			SSubWindowWidthValue();
			SSubWindowResize();

			OkButton.DialogResult = DialogResult.OK;
			cancelButton.DialogResult = DialogResult.Cancel;

			Text += title;
			contextLabel.Text = context;
			textBox.Text = Value;

			switch (enable) {
				case EditStringEnable.OnlyRead:
					defButton.Visible = false;
					OnlyReadCheckBox.Visible = true;

					OnlyReadCheckBox.Text += onlyReadMessage;
					textBox.ReadOnly = true;

					OkButton.DialogResult = cancelButton.DialogResult = DialogResult.OK;
					AcceptButton = cancelButton;
					break;
				case EditStringEnable.DefaultValue:
					defButton.Visible = true;
					OnlyReadCheckBox.Visible = false;
					this.DefValue = defValue;
					break;
				case EditStringEnable.None:
				default:
					defButton.Visible = false;
					OnlyReadCheckBox.Visible = false;
					break;
			}

			

		}

		private void EditString_Load(object sender, EventArgs e) {
			//MaximumSize = MinimumSize = new Size(0, Height);
			// ↑ 避雷这种写法，可能会发生 MAX_宽度 = 高度 的奇葩现象，预期应是文档说的 =0 不限制宽度，F***，害我苦查半天 2026-12-15 22:57:03 

			int h = this.Height;
			this.MinimumSize = new Size((defButton.Visible ? (defButton.Left + defButton.Width + okButton_cancelButtonSpac) : cancelButtonRight)  + OkButton.Width + okButton_cancelButtonSpac + cancelButton.Width + cancelButtonRight, h);
			//this.MaximumSize = new Size(int.MaxValue, h);
			this.MaximumSize = new Size(SystemInformation.MaxWindowTrackSize.Width, h);
			//                          ↑ ----------------------------------------
			//                          AI 说使用 int MAX 值可能造成 DPI 等计算的溢出问题，好像确实是的，故修改为此值

			textBox.SelectAll();
		}

		/// <summary>
		/// 单行字符串编辑窗口
		/// </summary>
		/// <param name="title">窗口标题，以 `Edit String: <see cref="title"/>` 显示</param>
		/// <param name="context">描述文本，显示在文本框上</param>
		/// <param name="defValue">默认文本，需要在 <see cref="enable"/> 启用 <see cref="EditStringEnable.DefaultValue"/> 才使用</param>
		/// <param name="onlyReadMessage">默认文本，需要在 <see cref="enable"/> 启用 <see cref="EditStringEnable.OnlyRead"/> 才使用</param>
		/// <param name="value">值</param>
		/// <param name="enable">启用的额外功能，参见 <seealso cref="EditStringEnable"/></param>
		/// <param name="owner">IWin32Window owner， 默认为 <code>null</code></param>
		/// <returns>运行结果状态，参见<seealso cref="EditStringResult"/></returns>
		public static EditStringResult EditStringWindowDlg(
			string title,
			string context,
			string defValue,
			string onlyReadMessage,
			ref string value,
			EditStringEnable enable,
			IWin32Window owner = null
		) {
			using (var dlg = new EditString(title, context, value, defValue, onlyReadMessage, enable)) {
				var result = dlg.ShowDialog(owner);
				if (result == DialogResult.OK) {
					value = dlg.EditedValue;
					return EditStringResult.OK;
				}
				return EditStringResult.Cancel;
			}
		}

		/// <summary>
		/// 单行字符串编辑窗口，使用默认文本
		/// </summary>
		/// <param name="title">窗口标题，以 `Edit String: <see cref="title"/>` 显示</param>
		/// <param name="context">描述文本，显示在文本框上</param>
		/// <param name="defValue">默认文本</param>
		/// <param name="value">值</param>
		/// <returns>运行结果状态，参见<seealso cref="EditStringResult"/></returns>
		public static EditStringResult EditStringWindowDlg(string title, string context, string defValue, ref string value) {
			return EditStringWindowDlg(title, context, defValue, string.Empty, ref value, EditStringEnable.DefaultValue);
		}

		/// <summary>
		/// 只读单行字符串编辑窗口
		/// </summary>
		/// <param name="title">窗口标题，以 `Edit String: <see cref="title"/>` 显示</param>
		/// <param name="context">描述文本，显示在文本框上</param>
		/// <param name="onlyReadMessage">为啥只读？</param>
		/// <param name="value">值</param>
		/// <returns>运行结果状态，参见<seealso cref="EditStringResult"/></returns>
		public static EditStringResult EditStringWindowDlg(string title, string context, string onlyReadMessage, string value) {
			return EditStringWindowDlg(title, context, string.Empty, onlyReadMessage, ref value, EditStringEnable.OnlyRead);
		}

		/// <summary>
		/// 单行字符串编辑窗口
		/// </summary>
		/// <param name="title">窗口标题，以 `Edit String: <see cref="title"/>` 显示</param>
		/// <param name="context">描述文本，显示在文本框上</param>
		/// <param name="value">值</param>
		/// <returns>运行结果状态，参见<seealso cref="EditStringResult"/></returns>
		public static EditStringResult EditStringWindowDlg(string title, string context, ref string value) {
			return EditStringWindowDlg(title, context, string.Empty, string.Empty, ref value, EditStringEnable.None);
		}

		private void InitializeComponent() {
			ComponentResourceManager resources = new ComponentResourceManager(typeof(EditString));
			contextLabel = new Label();
			textBox = new TextBox();
			cancelButton = new Button();
			OkButton = new Button();
			defButton = new Button();
			OnlyReadCheckBox = new CheckBox();
			SuspendLayout();
			// 
			// contextLabel
			// 
			resources.ApplyResources(contextLabel, "contextLabel");
			contextLabel.Name = "contextLabel";
			// 
			// textBox
			// 
			resources.ApplyResources(textBox, "textBox");
			textBox.Name = "textBox";
			// 
			// cancelButton
			// 
			resources.ApplyResources(cancelButton, "cancelButton");
			cancelButton.Name = "cancelButton";
			cancelButton.UseVisualStyleBackColor = true;
			// 
			// OkButton
			// 
			resources.ApplyResources(OkButton, "OkButton");
			OkButton.Name = "OkButton";
			OkButton.UseVisualStyleBackColor = true;
			// 
			// defButton
			// 
			resources.ApplyResources(defButton, "defButton");
			defButton.Name = "defButton";
			defButton.UseVisualStyleBackColor = true;
			defButton.Click += defButton_Click_1;
			// 
			// OnlyReadCheckBox
			// 
			resources.ApplyResources(OnlyReadCheckBox, "OnlyReadCheckBox");
			OnlyReadCheckBox.Checked = true;
			OnlyReadCheckBox.CheckState = CheckState.Checked;
			OnlyReadCheckBox.Name = "OnlyReadCheckBox";
			OnlyReadCheckBox.TabStop = false;
			OnlyReadCheckBox.UseVisualStyleBackColor = true;
			OnlyReadCheckBox.CheckedChanged += OnlyReadCheckBox_CheckedChanged;
			// 
			// EditString
			// 
			AcceptButton = OkButton;
			resources.ApplyResources(this, "$this");
			CancelButton = cancelButton;
			Controls.Add(OnlyReadCheckBox);
			Controls.Add(defButton);
			Controls.Add(OkButton);
			Controls.Add(cancelButton);
			Controls.Add(textBox);
			Controls.Add(contextLabel);
			FormScreenCaptureMode = ScreenCaptureMode.HideWindow;
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "EditString";
			ShowIcon = false;
			ShowInTaskbar = false;
			Load += EditString_Load;
			DpiChanged += EditString_DpiChanged;
			Resize += EditString_Resize;
			ResumeLayout(false);
			PerformLayout();

		}

		private TextBox textBox;
		private Button OkButton;
		private Button cancelButton;
		private Label contextLabel;
		private Button defButton;
		private CheckBox OnlyReadCheckBox;

		private void defButton_Click_1(object sender, EventArgs e) {
			textBox.Text = this.DefValue;
		}

		private void OnlyReadCheckBox_CheckedChanged(object sender, EventArgs e) {
			OnlyReadCheckBox.AutoCheck = false;
			OnlyReadCheckBox.Checked = true;
		}

		private void EditString_Resize(object sender, EventArgs e) {
			SSubWindowResize();
		}

		private void EditString_DpiChanged(object sender, DpiChangedEventArgs e) {
			SSubWindowWidthValue();
		}

		/// <summary>
		/// 初始化窗口大小变化时的量
		/// </summary>
		private void SSubWindowWidthValue() {
			// 计算现行下各个控件的参数，方便修改大小时使用
			textBoxRight = this.Width - (textBox.Left + textBox.Width);
			cancelButtonRight = this.Width - (cancelButton.Width + cancelButton.Left);
			okButton_cancelButtonSpac = cancelButton.Left - (OkButton.Left + OkButton.Width);
		}

		/// <summary>
		/// 窗口大小变化重设控件位置和大小
		/// </summary>
		private void SSubWindowResize() {
			textBox.Width = this.Width - textBox.Left - textBoxRight;
			//                           ↑ 此处是为了抵消文本框的左边距

			cancelButton.Left = this.Width - cancelButtonRight - cancelButton.Width;
			OkButton.Left = cancelButton.Left - okButton_cancelButtonSpac - OkButton.Width;

			contextLabel.Width = this.Width - 2 * textBoxRight; // 复用一下，反正也是按这个量对齐的
			OnlyReadCheckBox.Width = OkButton.Left - 2 * textBoxRight;
		}

		//private
	}
}
