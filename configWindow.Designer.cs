namespace NewFile__ {
	partial class configWindow {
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(configWindow));
			TabControl = new TabControl();
			MainWindowTabPage = new TabPage();
			main_useNoneTitleBar = new CheckBox();
			main_useNoTextStyle = new CheckBox();
			main_LoseClose = new CheckBox();
			useNoButtonStyle = new CheckBox();
			menuTabPage = new TabPage();
			label2 = new Label();
			menu_tabControl = new TabControl();
			menu_dirBackground = new TabPage();
			menu_dirBack_regisrty = new Button();
			menu_dirBack_enable = new CheckBox();
			menu_dirBack_place = new GroupBox();
			menu_dirBack_placeCombo = new ComboBox();
			label5 = new Label();
			menu_dirBack_group = new GroupBox();
			menu_dirBack_icon_useUAC = new CheckBox();
			menu_dirBack_icon_iconBox = new PictureBox();
			menu_dirBack_icon_removeButton = new Button();
			menu_dirBack_icon_selectButton = new Button();
			label4 = new Label();
			menu_dirBack_text = new TextBox();
			label3 = new Label();
			menu_add = new TabPage();
			menu_add_openRegTypeName = new Button();
			menu_add_openRegExtension = new Button();
			menu_add_place = new GroupBox();
			comboBox1 = new ComboBox();
			label10 = new Label();
			menu_add_icon = new GroupBox();
			menu_add_icon_remove = new Button();
			menu_add_icon_select = new Button();
			menu_add_iconBox = new PictureBox();
			label9 = new Label();
			menu_add_friendlyTypeName = new TextBox();
			label8 = new Label();
			menu_add_typeName = new TextBox();
			label7 = new Label();
			menu_add_extension = new TextBox();
			label6 = new Label();
			menu_add_enable = new CheckBox();
			HistoryTabPage = new TabPage();
			history_max_numSel = new NumericUpDown();
			label11 = new Label();
			button1 = new Button();
			history_useExtensionHistory = new CheckBox();
			UninstallTabPage = new TabPage();
			uninstallButton = new Button();
			UninstallCheckBox = new CheckBox();
			label1 = new Label();
			advancedTabPage = new TabPage();
			button3 = new Button();
			label12 = new Label();
			cancelButton = new Button();
			applyButton = new Button();
			okButton = new Button();
			aboutButton = new Button();
			helpButton = new Button();
			TabControl.SuspendLayout();
			MainWindowTabPage.SuspendLayout();
			menuTabPage.SuspendLayout();
			menu_tabControl.SuspendLayout();
			menu_dirBackground.SuspendLayout();
			menu_dirBack_place.SuspendLayout();
			menu_dirBack_group.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)menu_dirBack_icon_iconBox).BeginInit();
			menu_add.SuspendLayout();
			menu_add_place.SuspendLayout();
			menu_add_icon.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)menu_add_iconBox).BeginInit();
			HistoryTabPage.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)history_max_numSel).BeginInit();
			UninstallTabPage.SuspendLayout();
			advancedTabPage.SuspendLayout();
			SuspendLayout();
			// 
			// TabControl
			// 
			TabControl.Controls.Add(MainWindowTabPage);
			TabControl.Controls.Add(menuTabPage);
			TabControl.Controls.Add(HistoryTabPage);
			TabControl.Controls.Add(UninstallTabPage);
			TabControl.Controls.Add(advancedTabPage);
			resources.ApplyResources(TabControl, "TabControl");
			TabControl.Name = "TabControl";
			TabControl.SelectedIndex = 0;
			// 
			// MainWindowTabPage
			// 
			MainWindowTabPage.Controls.Add(main_useNoneTitleBar);
			MainWindowTabPage.Controls.Add(main_useNoTextStyle);
			MainWindowTabPage.Controls.Add(main_LoseClose);
			MainWindowTabPage.Controls.Add(useNoButtonStyle);
			resources.ApplyResources(MainWindowTabPage, "MainWindowTabPage");
			MainWindowTabPage.Name = "MainWindowTabPage";
			MainWindowTabPage.UseVisualStyleBackColor = true;
			// 
			// main_useNoneTitleBar
			// 
			resources.ApplyResources(main_useNoneTitleBar, "main_useNoneTitleBar");
			main_useNoneTitleBar.Name = "main_useNoneTitleBar";
			main_useNoneTitleBar.UseVisualStyleBackColor = true;
			// 
			// main_useNoTextStyle
			// 
			resources.ApplyResources(main_useNoTextStyle, "main_useNoTextStyle");
			main_useNoTextStyle.Name = "main_useNoTextStyle";
			main_useNoTextStyle.UseVisualStyleBackColor = true;
			main_useNoTextStyle.CheckedChanged += main_useNoTextStyle_CheckedChanged;
			// 
			// main_LoseClose
			// 
			resources.ApplyResources(main_LoseClose, "main_LoseClose");
			main_LoseClose.Name = "main_LoseClose";
			main_LoseClose.UseVisualStyleBackColor = true;
			main_LoseClose.Leave += main_LoseClose_Leave;
			// 
			// useNoButtonStyle
			// 
			resources.ApplyResources(useNoButtonStyle, "useNoButtonStyle");
			useNoButtonStyle.Name = "useNoButtonStyle";
			useNoButtonStyle.UseVisualStyleBackColor = true;
			useNoButtonStyle.CheckedChanged += useNoButtonStyle_CheckedChanged;
			// 
			// menuTabPage
			// 
			menuTabPage.Controls.Add(label2);
			menuTabPage.Controls.Add(menu_tabControl);
			resources.ApplyResources(menuTabPage, "menuTabPage");
			menuTabPage.Name = "menuTabPage";
			menuTabPage.UseVisualStyleBackColor = true;
			// 
			// label2
			// 
			resources.ApplyResources(label2, "label2");
			label2.Name = "label2";
			// 
			// menu_tabControl
			// 
			menu_tabControl.Controls.Add(menu_dirBackground);
			menu_tabControl.Controls.Add(menu_add);
			resources.ApplyResources(menu_tabControl, "menu_tabControl");
			menu_tabControl.Name = "menu_tabControl";
			menu_tabControl.SelectedIndex = 0;
			// 
			// menu_dirBackground
			// 
			menu_dirBackground.Controls.Add(menu_dirBack_regisrty);
			menu_dirBackground.Controls.Add(menu_dirBack_enable);
			menu_dirBackground.Controls.Add(menu_dirBack_place);
			menu_dirBackground.Controls.Add(menu_dirBack_group);
			menu_dirBackground.Controls.Add(menu_dirBack_text);
			menu_dirBackground.Controls.Add(label3);
			resources.ApplyResources(menu_dirBackground, "menu_dirBackground");
			menu_dirBackground.Name = "menu_dirBackground";
			menu_dirBackground.UseVisualStyleBackColor = true;
			// 
			// menu_dirBack_regisrty
			// 
			resources.ApplyResources(menu_dirBack_regisrty, "menu_dirBack_regisrty");
			menu_dirBack_regisrty.Name = "menu_dirBack_regisrty";
			menu_dirBack_regisrty.UseVisualStyleBackColor = true;
			menu_dirBack_regisrty.Click += menu_dirBack_regisrty_Click_1;
			// 
			// menu_dirBack_enable
			// 
			resources.ApplyResources(menu_dirBack_enable, "menu_dirBack_enable");
			menu_dirBack_enable.Name = "menu_dirBack_enable";
			menu_dirBack_enable.UseVisualStyleBackColor = true;
			// 
			// menu_dirBack_place
			// 
			menu_dirBack_place.Controls.Add(menu_dirBack_placeCombo);
			menu_dirBack_place.Controls.Add(label5);
			resources.ApplyResources(menu_dirBack_place, "menu_dirBack_place");
			menu_dirBack_place.Name = "menu_dirBack_place";
			menu_dirBack_place.TabStop = false;
			// 
			// menu_dirBack_placeCombo
			// 
			menu_dirBack_placeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
			menu_dirBack_placeCombo.FormattingEnabled = true;
			menu_dirBack_placeCombo.Items.AddRange(new object[] { resources.GetString("menu_dirBack_placeCombo.Items"), resources.GetString("menu_dirBack_placeCombo.Items1"), resources.GetString("menu_dirBack_placeCombo.Items2") });
			resources.ApplyResources(menu_dirBack_placeCombo, "menu_dirBack_placeCombo");
			menu_dirBack_placeCombo.Name = "menu_dirBack_placeCombo";
			// 
			// label5
			// 
			resources.ApplyResources(label5, "label5");
			label5.Name = "label5";
			// 
			// menu_dirBack_group
			// 
			menu_dirBack_group.Controls.Add(menu_dirBack_icon_useUAC);
			menu_dirBack_group.Controls.Add(menu_dirBack_icon_iconBox);
			menu_dirBack_group.Controls.Add(menu_dirBack_icon_removeButton);
			menu_dirBack_group.Controls.Add(menu_dirBack_icon_selectButton);
			menu_dirBack_group.Controls.Add(label4);
			resources.ApplyResources(menu_dirBack_group, "menu_dirBack_group");
			menu_dirBack_group.Name = "menu_dirBack_group";
			menu_dirBack_group.TabStop = false;
			// 
			// menu_dirBack_icon_useUAC
			// 
			resources.ApplyResources(menu_dirBack_icon_useUAC, "menu_dirBack_icon_useUAC");
			menu_dirBack_icon_useUAC.Name = "menu_dirBack_icon_useUAC";
			menu_dirBack_icon_useUAC.UseVisualStyleBackColor = true;
			// 
			// menu_dirBack_icon_iconBox
			// 
			resources.ApplyResources(menu_dirBack_icon_iconBox, "menu_dirBack_icon_iconBox");
			menu_dirBack_icon_iconBox.Name = "menu_dirBack_icon_iconBox";
			menu_dirBack_icon_iconBox.TabStop = false;
			menu_dirBack_icon_iconBox.Click += menu_dirBack_icon_iconBox_Click;
			// 
			// menu_dirBack_icon_removeButton
			// 
			resources.ApplyResources(menu_dirBack_icon_removeButton, "menu_dirBack_icon_removeButton");
			menu_dirBack_icon_removeButton.Name = "menu_dirBack_icon_removeButton";
			menu_dirBack_icon_removeButton.UseVisualStyleBackColor = true;
			menu_dirBack_icon_removeButton.Click += menu_dirBack_icon_removeButton_Click;
			// 
			// menu_dirBack_icon_selectButton
			// 
			resources.ApplyResources(menu_dirBack_icon_selectButton, "menu_dirBack_icon_selectButton");
			menu_dirBack_icon_selectButton.Name = "menu_dirBack_icon_selectButton";
			menu_dirBack_icon_selectButton.UseVisualStyleBackColor = true;
			menu_dirBack_icon_selectButton.Click += menu_dirBack_icon_selectButton_Click;
			// 
			// label4
			// 
			resources.ApplyResources(label4, "label4");
			label4.Name = "label4";
			// 
			// menu_dirBack_text
			// 
			resources.ApplyResources(menu_dirBack_text, "menu_dirBack_text");
			menu_dirBack_text.Name = "menu_dirBack_text";
			// 
			// label3
			// 
			resources.ApplyResources(label3, "label3");
			label3.Name = "label3";
			// 
			// menu_add
			// 
			menu_add.Controls.Add(menu_add_openRegTypeName);
			menu_add.Controls.Add(menu_add_openRegExtension);
			menu_add.Controls.Add(menu_add_place);
			menu_add.Controls.Add(menu_add_icon);
			menu_add.Controls.Add(menu_add_friendlyTypeName);
			menu_add.Controls.Add(label8);
			menu_add.Controls.Add(menu_add_typeName);
			menu_add.Controls.Add(label7);
			menu_add.Controls.Add(menu_add_extension);
			menu_add.Controls.Add(label6);
			menu_add.Controls.Add(menu_add_enable);
			resources.ApplyResources(menu_add, "menu_add");
			menu_add.Name = "menu_add";
			menu_add.UseVisualStyleBackColor = true;
			// 
			// menu_add_openRegTypeName
			// 
			resources.ApplyResources(menu_add_openRegTypeName, "menu_add_openRegTypeName");
			menu_add_openRegTypeName.Name = "menu_add_openRegTypeName";
			menu_add_openRegTypeName.UseVisualStyleBackColor = true;
			menu_add_openRegTypeName.Click += menu_add_openRegTypeName_Click;
			// 
			// menu_add_openRegExtension
			// 
			resources.ApplyResources(menu_add_openRegExtension, "menu_add_openRegExtension");
			menu_add_openRegExtension.Name = "menu_add_openRegExtension";
			menu_add_openRegExtension.UseVisualStyleBackColor = true;
			menu_add_openRegExtension.Click += menu_add_openRegExtension_Click_1;
			// 
			// menu_add_place
			// 
			menu_add_place.Controls.Add(comboBox1);
			menu_add_place.Controls.Add(label10);
			resources.ApplyResources(menu_add_place, "menu_add_place");
			menu_add_place.Name = "menu_add_place";
			menu_add_place.TabStop = false;
			// 
			// comboBox1
			// 
			comboBox1.DisplayMember = "1";
			comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
			resources.ApplyResources(comboBox1, "comboBox1");
			comboBox1.FormattingEnabled = true;
			comboBox1.Items.AddRange(new object[] { resources.GetString("comboBox1.Items"), resources.GetString("comboBox1.Items1") });
			comboBox1.Name = "comboBox1";
			// 
			// label10
			// 
			resources.ApplyResources(label10, "label10");
			label10.Name = "label10";
			// 
			// menu_add_icon
			// 
			menu_add_icon.Controls.Add(menu_add_icon_remove);
			menu_add_icon.Controls.Add(menu_add_icon_select);
			menu_add_icon.Controls.Add(menu_add_iconBox);
			menu_add_icon.Controls.Add(label9);
			resources.ApplyResources(menu_add_icon, "menu_add_icon");
			menu_add_icon.Name = "menu_add_icon";
			menu_add_icon.TabStop = false;
			// 
			// menu_add_icon_remove
			// 
			resources.ApplyResources(menu_add_icon_remove, "menu_add_icon_remove");
			menu_add_icon_remove.Name = "menu_add_icon_remove";
			menu_add_icon_remove.UseVisualStyleBackColor = true;
			menu_add_icon_remove.Click += menu_add_icon_remove_Click;
			// 
			// menu_add_icon_select
			// 
			resources.ApplyResources(menu_add_icon_select, "menu_add_icon_select");
			menu_add_icon_select.Name = "menu_add_icon_select";
			menu_add_icon_select.UseVisualStyleBackColor = true;
			menu_add_icon_select.Click += menu_add_icon_select_Click;
			// 
			// menu_add_iconBox
			// 
			resources.ApplyResources(menu_add_iconBox, "menu_add_iconBox");
			menu_add_iconBox.Name = "menu_add_iconBox";
			menu_add_iconBox.TabStop = false;
			menu_add_iconBox.Click += pictureBox1_Click;
			// 
			// label9
			// 
			resources.ApplyResources(label9, "label9");
			label9.Name = "label9";
			// 
			// menu_add_friendlyTypeName
			// 
			resources.ApplyResources(menu_add_friendlyTypeName, "menu_add_friendlyTypeName");
			menu_add_friendlyTypeName.Name = "menu_add_friendlyTypeName";
			// 
			// label8
			// 
			resources.ApplyResources(label8, "label8");
			label8.Name = "label8";
			// 
			// menu_add_typeName
			// 
			resources.ApplyResources(menu_add_typeName, "menu_add_typeName");
			menu_add_typeName.Name = "menu_add_typeName";
			menu_add_typeName.ReadOnly = true;
			// 
			// label7
			// 
			resources.ApplyResources(label7, "label7");
			label7.Name = "label7";
			// 
			// menu_add_extension
			// 
			resources.ApplyResources(menu_add_extension, "menu_add_extension");
			menu_add_extension.Name = "menu_add_extension";
			menu_add_extension.ReadOnly = true;
			// 
			// label6
			// 
			resources.ApplyResources(label6, "label6");
			label6.Name = "label6";
			// 
			// menu_add_enable
			// 
			resources.ApplyResources(menu_add_enable, "menu_add_enable");
			menu_add_enable.Name = "menu_add_enable";
			menu_add_enable.UseVisualStyleBackColor = true;
			// 
			// HistoryTabPage
			// 
			HistoryTabPage.Controls.Add(history_max_numSel);
			HistoryTabPage.Controls.Add(label11);
			HistoryTabPage.Controls.Add(button1);
			HistoryTabPage.Controls.Add(history_useExtensionHistory);
			resources.ApplyResources(HistoryTabPage, "HistoryTabPage");
			HistoryTabPage.Name = "HistoryTabPage";
			HistoryTabPage.UseVisualStyleBackColor = true;
			// 
			// history_max_numSel
			// 
			resources.ApplyResources(history_max_numSel, "history_max_numSel");
			history_max_numSel.Name = "history_max_numSel";
			history_max_numSel.Value = new decimal(new int[] { 30, 0, 0, 0 });
			// 
			// label11
			// 
			resources.ApplyResources(label11, "label11");
			label11.Name = "label11";
			// 
			// button1
			// 
			resources.ApplyResources(button1, "button1");
			button1.Name = "button1";
			button1.UseVisualStyleBackColor = true;
			button1.Click += button1_Click;
			// 
			// history_useExtensionHistory
			// 
			resources.ApplyResources(history_useExtensionHistory, "history_useExtensionHistory");
			history_useExtensionHistory.Name = "history_useExtensionHistory";
			history_useExtensionHistory.UseVisualStyleBackColor = true;
			// 
			// UninstallTabPage
			// 
			UninstallTabPage.Controls.Add(uninstallButton);
			UninstallTabPage.Controls.Add(UninstallCheckBox);
			UninstallTabPage.Controls.Add(label1);
			resources.ApplyResources(UninstallTabPage, "UninstallTabPage");
			UninstallTabPage.Name = "UninstallTabPage";
			UninstallTabPage.UseVisualStyleBackColor = true;
			// 
			// uninstallButton
			// 
			resources.ApplyResources(uninstallButton, "uninstallButton");
			uninstallButton.Name = "uninstallButton";
			uninstallButton.UseVisualStyleBackColor = true;
			// 
			// UninstallCheckBox
			// 
			resources.ApplyResources(UninstallCheckBox, "UninstallCheckBox");
			UninstallCheckBox.Name = "UninstallCheckBox";
			UninstallCheckBox.UseVisualStyleBackColor = true;
			UninstallCheckBox.CheckedChanged += UninstallCheckBox_CheckedChanged;
			// 
			// label1
			// 
			resources.ApplyResources(label1, "label1");
			label1.Name = "label1";
			// 
			// advancedTabPage
			// 
			advancedTabPage.Controls.Add(button3);
			advancedTabPage.Controls.Add(label12);
			resources.ApplyResources(advancedTabPage, "advancedTabPage");
			advancedTabPage.Name = "advancedTabPage";
			advancedTabPage.UseVisualStyleBackColor = true;
			// 
			// button3
			// 
			resources.ApplyResources(button3, "button3");
			button3.Name = "button3";
			button3.UseVisualStyleBackColor = true;
			button3.Click += button3_Click;
			// 
			// label12
			// 
			resources.ApplyResources(label12, "label12");
			label12.Name = "label12";
			// 
			// cancelButton
			// 
			resources.ApplyResources(cancelButton, "cancelButton");
			cancelButton.Name = "cancelButton";
			cancelButton.UseVisualStyleBackColor = true;
			cancelButton.Click += cancelButton_Click;
			// 
			// applyButton
			// 
			resources.ApplyResources(applyButton, "applyButton");
			applyButton.Name = "applyButton";
			applyButton.UseVisualStyleBackColor = true;
			applyButton.Click += applyButton_Click;
			// 
			// okButton
			// 
			resources.ApplyResources(okButton, "okButton");
			okButton.Name = "okButton";
			okButton.UseVisualStyleBackColor = true;
			okButton.Click += okButton_Click;
			// 
			// aboutButton
			// 
			resources.ApplyResources(aboutButton, "aboutButton");
			aboutButton.Name = "aboutButton";
			aboutButton.UseVisualStyleBackColor = true;
			// 
			// helpButton
			// 
			resources.ApplyResources(helpButton, "helpButton");
			helpButton.Name = "helpButton";
			helpButton.UseVisualStyleBackColor = true;
			// 
			// configWindow
			// 
			AcceptButton = okButton;
			resources.ApplyResources(this, "$this");
			AutoScaleMode = AutoScaleMode.Font;
			CancelButton = cancelButton;
			Controls.Add(helpButton);
			Controls.Add(aboutButton);
			Controls.Add(okButton);
			Controls.Add(applyButton);
			Controls.Add(cancelButton);
			Controls.Add(TabControl);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "configWindow";
			TabControl.ResumeLayout(false);
			MainWindowTabPage.ResumeLayout(false);
			MainWindowTabPage.PerformLayout();
			menuTabPage.ResumeLayout(false);
			menuTabPage.PerformLayout();
			menu_tabControl.ResumeLayout(false);
			menu_dirBackground.ResumeLayout(false);
			menu_dirBackground.PerformLayout();
			menu_dirBack_place.ResumeLayout(false);
			menu_dirBack_place.PerformLayout();
			menu_dirBack_group.ResumeLayout(false);
			menu_dirBack_group.PerformLayout();
			((System.ComponentModel.ISupportInitialize)menu_dirBack_icon_iconBox).EndInit();
			menu_add.ResumeLayout(false);
			menu_add.PerformLayout();
			menu_add_place.ResumeLayout(false);
			menu_add_place.PerformLayout();
			menu_add_icon.ResumeLayout(false);
			menu_add_icon.PerformLayout();
			((System.ComponentModel.ISupportInitialize)menu_add_iconBox).EndInit();
			HistoryTabPage.ResumeLayout(false);
			HistoryTabPage.PerformLayout();
			((System.ComponentModel.ISupportInitialize)history_max_numSel).EndInit();
			UninstallTabPage.ResumeLayout(false);
			UninstallTabPage.PerformLayout();
			advancedTabPage.ResumeLayout(false);
			advancedTabPage.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private TabControl TabControl;
		private TabPage menuTabPage;
		private TabPage MainWindowTabPage;
		private Button cancelButton;
		private Button applyButton;
		private Button okButton;
		private TabPage HistoryTabPage;
		private Button aboutButton;
		private TabPage UninstallTabPage;
		private Label label1;
		private Button uninstallButton;
		private CheckBox UninstallCheckBox;
		private Label label2;
		private TabControl menu_tabControl;
		private TabPage menu_dirBackground;
		private TabPage menu_add;
		private GroupBox menu_dirBack_group;
		private Label label4;
		private TextBox menu_dirBack_text;
		private Label label3;
		private PictureBox menu_dirBack_icon_iconBox;
		private Button menu_dirBack_icon_removeButton;
		private Button menu_dirBack_icon_selectButton;
		private CheckBox menu_dirBack_icon_useUAC;
		private GroupBox menu_dirBack_place;
		private Label label5;
		private CheckBox menu_dirBack_enable;
		private ComboBox menu_dirBack_placeCombo;
		private Button menu_dirBack_regisrty;
		private CheckBox menu_add_enable;
		private TextBox menu_add_typeName;
		private Label label7;
		private TextBox menu_add_extension;
		private Label label6;
		private Label label8;
		private GroupBox menu_add_icon;
		private Button menu_add_icon_select;
		private PictureBox menu_add_iconBox;
		private Label label9;
		private TextBox menu_add_friendlyTypeName;
		private Button menu_add_icon_remove;
		private GroupBox menu_add_place;
		private ComboBox comboBox1;
		private Label label10;
		private Button menu_add_openRegExtension;
		private Button menu_add_openRegTypeName;
		private CheckBox useNoButtonStyle;
		private CheckBox history_useExtensionHistory;
		private CheckBox main_LoseClose;
		private Button button1;
		private Button helpButton;
		private CheckBox main_useNoTextStyle;
		private NumericUpDown history_max_numSel;
		private Label label11;
		private TabPage advancedTabPage;
		private Label label12;
		private Button button3;
		private CheckBox main_useNoneTitleBar;
	}
}