using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection.Metadata;
using System.Resources;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Windows.Forms;

namespace NewFile__ {
	public partial class AboutWindow : Form {

		const string PROGRAM_GITHUB = "https://github.com/admincmd-a/newfile";
		const string PROGRAM_KILL_BUG = "https://github.com/admincmd-a/newfile/issues";
		const string PROGRAM_WEBSITE = "https://github.com/admincmd-a/newfile";
		const string AUTHOR_GITHUB = "https://github.com/admincmd-a";
		const string AUTHOR_WEBSITE = "https://admincmd.xyz";
		const string AUTHOR_BILIBILI = "https://space.bilibili.com/518747636";

		// 软件列表文件放在程序目录下，内容为一个 JSON 数组。
		const string SOFTWARE_DATA_FILE = "software.json";
		// 译者名单文件放在程序目录下，内容为一个 JSON 数组。
		const string TRANSLATOR_DATA_FILE = "translator.json";
		const string THANKS_RTF_FILE = "thanks.rtf";
		const string AUTHOR_TALK_RTF_FILE = "talk.rtf";
		const int MAX_TAB_PAGES = 10;

		private readonly List<SoftwareInfo> softwareList = new List<SoftwareInfo>();
		private readonly List<TranslatorTabLanguageList> translatorList = new List<TranslatorTabLanguageList>();
		private string currentSoftwareUrl = string.Empty;

		#region 国际化
		private static readonly ResourceManager StringResources =
			new ResourceManager(typeof(AboutWindow).Namespace + ".Resource", typeof(AboutWindow).Assembly);

		private static string GetString(string name) {
			string value = StringResources.GetString(name, CultureInfo.CurrentUICulture);
			return value ?? name;
		}

		private static string FormatString(string name, params object[] args) {
			return string.Format(CultureInfo.CurrentCulture, GetString(name), args);
		}
		#endregion

		public AboutWindow() {
			InitializeComponent();

			LastButton.Enabled = false;


			// --- 第三方软件 ---
			rs_ListBox.SelectedIndexChanged += rs_ListBox_SelectedIndexChanged;
			rs_link.LinkClicked += rs_link_LinkClicked;

			// 标题和 URL 按原文显示，避免 “&” 被当作助记符引起歧义。
			rs_title.UseMnemonic = false;
			rs_ver.UseMnemonic = false;
			rs_link.UseMnemonic = false;
			// --- END ---

			// --- 译者名单 ---
			translator_tree.AfterSelect += translator_tree_AfterSelect;
			// --- END ---
		}

		protected override void OnLoad(EventArgs e) {
			base.OnLoad(e);
			LoadSoftwareList();
			LoadTranslatorList();
			LoadThanksDocument(THANKS_RTF_FILE, thanks_rtfBox);
			LoadThanksDocument(AUTHOR_TALK_RTF_FILE, other_authorTalk_richTextBox);
		}

		#region 第三方软件列表 UI 逻辑
		private void LoadSoftwareList() {
			softwareList.Clear();
			rs_ListBox.BeginUpdate();
			rs_ListBox.Items.Clear();
			rs_ListBox.EndUpdate();
			ShowSoftware(null);

			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SOFTWARE_DATA_FILE);
			try {
				if (!File.Exists(path)) {
					MessageBox.Show(this, FormatString("about.softwareList.fileNotFound", path),
						GetString("about.softwareList.readFailed"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				var serializer = new DataContractJsonSerializer(typeof(List<SoftwareInfo>));
				using (FileStream stream = File.OpenRead(path)) {
					var loaded = serializer.ReadObject(stream) as List<SoftwareInfo>;
					if (loaded != null) {
						softwareList.AddRange(loaded);
					}
				}

				rs_ListBox.BeginUpdate();
				foreach (SoftwareInfo info in softwareList) {
					rs_ListBox.Items.Add(string.IsNullOrWhiteSpace(info.Title) ? GetString("about.unnamed") : info.Title);
				}
				rs_ListBox.EndUpdate();

				if (rs_ListBox.Items.Count > 0) {
					rs_ListBox.SelectedIndex = 0;
				}
			} catch (Exception ex) {
				MessageBox.Show(this, FormatString("about.softwareList.readError", path, ex.Message),
					GetString("about.softwareList.readFailed"), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void ShowSoftware(SoftwareInfo info) {
			currentSoftwareUrl = info == null ? string.Empty : (info.Url ?? string.Empty).Trim();

			rs_title.Text = info == null || string.IsNullOrWhiteSpace(info.Title) ? string.Empty : info.Title;
			rs_ver.Text = info == null || string.IsNullOrWhiteSpace(info.Version) ? string.Empty : info.Version;
			rs_link.Text = currentSoftwareUrl;
			rs_link.Enabled = currentSoftwareUrl.Length > 0;

			BuildSoftwareTabs(info);
		}

		private void BuildSoftwareTabs(SoftwareInfo info) {
			BuildTabs(rs_tabControl, info == null ? null : info.Tabs);
		}

		/// <summary>
		/// 按 Tabs 数组重建选项卡内容，软件列表和译者名单共用。
		/// </summary>
		private static void BuildTabs(TabControl tabControl, List<SubTabInfo> tabs) {
			tabControl.TabPages.Clear();
			if (tabs == null) {
				return;
			}

			foreach (SubTabInfo item in tabs) {
				if (tabControl.TabPages.Count >= MAX_TAB_PAGES) {
					break;
				}
				if (item == null) {
					continue;
				}

				string typeName = (item.Type ?? string.Empty).Trim();
				SubTabPageType type;
				if (typeName.Length == 0) {
					type = SubTabPageType.Text;
				} else if (!Enum.TryParse(typeName, true, out type)) {
					AddTextTab(tabControl, GetTabTitle(item), FormatString("about.tab.unsupportedType", typeName));
					continue;
				}

				AddPage(tabControl, type, item);
			}

			if (tabControl.TabPages.Count > 0) {
				tabControl.SelectedIndex = 0;
			}
		}

		private static string GetTabTitle(SubTabInfo item) {
			return item == null || string.IsNullOrWhiteSpace(item.Title) ? GetString("about.tab.details") : item.Title;
		}

		private void rs_ListBox_SelectedIndexChanged(object sender, EventArgs e) {
			int index = rs_ListBox.SelectedIndex;
			SoftwareInfo info = index >= 0 && index < softwareList.Count ? softwareList[index] : null;
			ShowSoftware(info);
		}
		#endregion

		#region 译者名单的加载
		/// <summary>
		/// 读取 translator.json，并按“语言 → 译者”的层级填充树形框。
		/// </summary>
		private void LoadTranslatorList() {
			translatorList.Clear();
			translator_tree.BeginUpdate();
			translator_tree.Nodes.Clear();
			translator_tree.EndUpdate();

			translator_tab.TabPages.Clear();
			translator_LanguageNameLabel.Text = string.Empty;
			translatorNameLabel.Text = string.Empty;

			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, TRANSLATOR_DATA_FILE);
			try {
				if (!File.Exists(path)) {
					MessageBox.Show(this, FormatString("about.translatorList.fileNotFound", path),
						GetString("about.translatorList.readFailed"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				var serializer = new DataContractJsonSerializer(typeof(List<TranslatorTabLanguageList>));
				using (FileStream stream = File.OpenRead(path)) {
					var loaded = serializer.ReadObject(stream) as List<TranslatorTabLanguageList>;
					if (loaded != null) {
						translatorList.AddRange(loaded);
					}
				}

				translator_tree.BeginUpdate();
				try {
					translator_tree.Nodes.Clear();
					foreach (TranslatorTabLanguageList language in translatorList) {
						if (language == null) {
							continue;
						}

						var root = new TreeNode(GetLanguageNodeText(language)) {
							Tag = language
						};

						if (language.Translators != null) {
							foreach (TranslatorTabInfo translator in language.Translators) {
								if (translator == null) {
									continue;
								}

								root.Nodes.Add(new TreeNode(
									string.IsNullOrWhiteSpace(translator.Name) ? GetString("about.unnamed") : translator.Name) {
									Tag = translator
								});
							}
						}

						translator_tree.Nodes.Add(root);
					}
				} finally {
					translator_tree.EndUpdate();
				}

				if (translator_tree.Nodes.Count > 0) {
					translator_tree.SelectedNode = translator_tree.Nodes[0];
					// 窗体尚未显示时设置 SelectedNode 不一定会触发 AfterSelect，这里显式刷新一次。
					ShowTranslatorNode(translator_tree.Nodes[0]);
				}
			} catch (Exception ex) {
				MessageBox.Show(this, FormatString("about.translatorList.readError", path, ex.Message),
					GetString("about.translatorList.readFailed"), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		/// <summary>
		/// 根节点显示为 “LanguageName (LanguageClass)”。
		/// </summary>
		private static string GetLanguageNodeText(TranslatorTabLanguageList language) {
			string languageName = language.LanguageName ?? string.Empty;
			string languageClass = language.LanguageClass ?? string.Empty;
			if (string.IsNullOrWhiteSpace(languageClass)) {
				return languageName;
			}
			return languageName + " (" + languageClass + ")";
		}

		private void translator_tree_AfterSelect(object sender, TreeViewEventArgs e) {
			ShowTranslatorNode(e.Node);
		}

		/// <summary>
		/// 根据选中的根节点/子节点刷新语言名和右侧标签页。
		/// </summary>
		private void ShowTranslatorNode(TreeNode node) {
			translator_tab.TabPages.Clear();
			translator_LanguageNameLabel.Text = string.Empty;
			translatorNameLabel.Text = string.Empty;

			if (node == null) {
				return;
			}

			// 根节点：显示该语言下的全部译者名单。
			if (node.Tag is TranslatorTabLanguageList language) {
				translator_LanguageNameLabel.Text = language.LanguageName ?? string.Empty;
				ShowTranslatorLanguage(language);
				return;
			}

			// 子节点：显示该译者的 Tabs。
			if (node.Tag is TranslatorTabInfo translator) {
				if (node.Parent != null && node.Parent.Tag is TranslatorTabLanguageList parentLanguage) {
					translator_LanguageNameLabel.Text = parentLanguage.LanguageName ?? string.Empty;
				}
				translatorNameLabel.Text = translator.Name ?? string.Empty;
				BuildTabs(translator_tab, translator.Tabs);
			}
		}

		/// <summary>
		/// 把一种语言下的所有译者姓名放进一个列表框标签页。
		/// </summary>
		private void ShowTranslatorLanguage(TranslatorTabLanguageList language) {
			var names = new List<string>();
			if (language.Translators != null) {
				foreach (TranslatorTabInfo translator in language.Translators) {
					if (translator == null || string.IsNullOrWhiteSpace(translator.Name)) {
						continue;
					}
					names.Add(translator.Name);
				}
			}

			var item = new SubTabInfo {
				Title = GetString("about.translatorList.title"),
				Type = SubTabPageType.ListBox.ToString(),
				Content = string.Join("\r\n", names.ToArray())
			};

			AddListBoxTab(translator_tab, item);
			if (translator_tab.TabPages.Count > 0) {
				translator_tab.SelectedIndex = 0;
			}
		}
		#endregion

		#region RTF 加载
		/// <summary>
		/// 从程序目录读取
		/// </summary>
		private void LoadThanksDocument(string file_path, RichTextBox box) {
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, file_path);

			if (!File.Exists(path)) {
				box.Clear();
				MessageBox.Show(this, FormatString("about.thanksList.fileNotFound", path),
					GetString("about.thanksList.readFailed"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// 复用加载逻辑
			LoadRTFDocument(box, new SubTabInfo {
				Title = GetString("about.thanksList.title"),
				Type = SubTabPageType.RTF.ToString(),
				FilePath = file_path
			});
		}
		#endregion

		#region 选项卡组件
		/// <summary>
		/// 添加一个文本页
		/// </summary>
		/// <param name="tabControl">目标选项卡</param>
		/// <param name="item">实际 JSON 数据</param>
		/// <returns>ADD OBJECT</returns>
		private static TabPage AddTextTab(TabControl tabControl, SubTabInfo item) {
			return AddTextTab(tabControl, GetTabTitle(item), GetTextTabContent(item));
		}

		/// <summary>
		/// 添加一个文本页。若该页通过 file 引用了外部文档，则优先显示文档内容。
		/// </summary>
		/// <param name="tabControl">要添加的选项卡，居最后</param>
		/// <param name="title">选项卡标题</param>
		/// <param name="content">文本内容，只读</param>
		/// <returns>添加的标签页对象</returns>
		private static TabPage AddTextTab(TabControl tabControl, string title, string content) {
			try {
				var page = new TabPage(title) {
					Padding = new Padding(0),
					UseVisualStyleBackColor = true
				};

				var textBox = new TextBox {
					BackColor = SystemColors.Window,
					BorderStyle = BorderStyle.None,
					Dock = DockStyle.Fill,
					Multiline = true,
					ReadOnly = true,
					ScrollBars = ScrollBars.Vertical, // 纵向滚动条
					WordWrap = true,             // OPEN 自动换行
					Text = content ?? string.Empty,
					SelectionStart = 0,
					SelectionLength = 0
				};

				page.Controls.Add(textBox);
				tabControl.TabPages.Add(page);

				return page;
			} catch {
				throw;
			}
		}

		/// <summary>
		/// 取得文本页应显示的内容：file 引用优先，其次使用 content。
		/// 引用失败时返回可直接展示的错误说明，保证标签页不会空白。
		/// </summary>
		private static string GetTextTabContent(SubTabInfo item) {
			if (item == null) {
				return string.Empty;
			}

			if (!TryLoadExternalDocument(item, out string fileContent, out string error)) {
				return item.Content ?? string.Empty;
			}

			return error ?? (fileContent ?? string.Empty);
		}

		/// <summary>
		/// 添加一个 《写字板》
		/// </summary>
		/// <param name="tabControl">欲添加的选项卡组</param>
		/// <param name="item">实际 JSON 数据</param>
		/// <returns>标签页</returns>
		private static TabPage AddRTFTab(TabControl tabControl, SubTabInfo item) {
			return AddRTFPage(tabControl, GetTabTitle(item), item);
		}

		/// <summary>
		/// 添加一个 《写字板》 页。RTF 正文或 file 引用的 RTF 文档都会按格式渲染。
		/// </summary>
		/// <param name="tabControl">欲添加的选项卡组</param>
		/// <param name="title">显式指定选项卡</param>
		/// <param name="item">实际 JSON 数据</param>
		/// <returns>标签页</returns>
		private static TabPage AddRTFPage(TabControl tabControl, string title, SubTabInfo item) {
			try {
				var page = new TabPage(title) {
					Padding = new Padding(0),
					UseVisualStyleBackColor = true
				};

				var RTFBox = new RichTextBox {
					BackColor = SystemColors.Window,
					BorderStyle = BorderStyle.None,
					Dock = DockStyle.Fill,
					Multiline = true,
					ScrollBars = RichTextBoxScrollBars.Vertical, // 纵向滚动条
					WordWrap = true,             // OPEN 自动换行
					DetectUrls = true            // RTF 中的 URL 可点击
				};

				LoadRTFDocument(RTFBox, item);
				RTFBox.ReadOnly = true;
				RTFBox.SelectionStart = 0;
				RTFBox.SelectionLength = 0;

				page.Controls.Add(RTFBox);
				tabControl.TabPages.Add(page);

				return page;
			} catch {
				throw;
			}
		}

		/// <summary>
		/// 将 RTF 文档载入 RichTextBox。
		/// 优先使用 file 引用的外部文档，否则使用 content；
		/// 必须是 “{\rtf” 开头的 RTF，遇到纯文本或非法 RTF 时退化为普通文本显示。
		/// </summary>
		private static void LoadRTFDocument(RichTextBox box, SubTabInfo item) {
			string content = item == null ? string.Empty : (item.Content ?? string.Empty);

			if (TryLoadExternalDocument(item, out string fileContent, out string error)) {
				if (error != null) {
					box.Text = error;
					return;
				}
				content = fileContent ?? string.Empty;
			}

			// 部分 RTF 文件末尾带 NUL 填充，直接交给 RichTextBox 会被判为非法 RTF。
			content = content.TrimEnd('\0');
			if (content.Length == 0) {
				box.Text = string.Empty;
				return;
			}

			if (!IsRTFDocument(content)) {
				box.Text = content;
				return;
			}

			try {
				box.Rtf = content;
			} catch (ArgumentException) {
				// RTF 语法不完整时 RichTextBox 会抛出异常，此时按纯文本显示，避免整个窗口加载失败。
				box.Text = content;
			}
		}

		/// <summary>
		/// 判断内容是否为 RTF（允许前面有 BOM 或空白）。
		/// </summary>
		private static bool IsRTFDocument(string content) {
			string text = (content ?? string.Empty).TrimStart('\uFEFF', ' ', '\t', '\r', '\n');
			return text.StartsWith(@"{\rtf", StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// 尝试读取 SubTabInfo 中 file 引用的外部文档。
		/// 返回 true 表示该项配置了 file（此时 content 为文档内容，或 error 为失败说明）。
		/// 未配置 file 时返回 false，由调用方回退到 content。
		/// </summary>
		private static bool TryLoadExternalDocument(SubTabInfo item, out string content, out string error) {
			content = null;
			error = null;

			string file = item == null ? string.Empty : (item.FilePath ?? string.Empty).Trim();
			if (file.Length == 0) {
				return false;
			}

			string path;
			try {
				// 相对路径基于程序目录解析，绝对路径则原样使用。
				path = Path.IsPathRooted(file)
					? Path.GetFullPath(file)
					: Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, file));
			} catch (Exception ex) {
				error = FormatString("about.document.invalidPath", file, ex.Message);
				return true;
			}

			try {
				if (!File.Exists(path)) {
					error = FormatString("about.document.fileNotFound", path);
					return true;
				}

				content = ReadDocumentText(path);
			} catch (Exception ex) {
				error = FormatString("about.document.readError", path, ex.Message);
			}

			return true;
		}

		/// <summary>
		/// 读取文本/RTF 文件。优先按 BOM 判断编码；
		/// 无 BOM 时先按严格 UTF-8 解码，失败再回退到系统默认编码（如 GBK）。
		/// </summary>
		private static string ReadDocumentText(string path) {
			byte[] bytes = File.ReadAllBytes(path);
			if (bytes.Length == 0) {
				return string.Empty;
			}

			if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF) {
				return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
			}
			if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE) {
				return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
			}
			if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF) {
				return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
			}

			try {
				return new UTF8Encoding(false, true).GetString(bytes);
			} catch (DecoderFallbackException) {
				return Encoding.Default.GetString(bytes);
			}
		}

		/// <summary>
		/// 添加一个列表框(内容以换行为界)
		/// </summary>
		/// <param name="tabControl">欲添加的选项卡组</param>
		/// <param name="item">实际 JSON 数据</param>
		/// <returns>标签页</returns>
		private static TabPage AddListBoxTab(TabControl tabControl, SubTabInfo item) {
			return AddListBoxTab(tabControl, GetTabTitle(item), item);
		}

		/// <summary>
		/// 添加一个列表框(内容以换行为界)
		/// </summary>
		/// <param name="tabControl">欲添加的选项卡组</param>
		/// <param name="title">显式指定选项卡</param>
		/// <param name="item">实际 JSON 数据</param>
		/// <returns>标签页</returns>
		private static TabPage AddListBoxTab(TabControl tabControl, string title, SubTabInfo item) {
			try {
				var page = new TabPage(title) {
					Padding = new Padding(0),
					UseVisualStyleBackColor = true
				};

				var ListBox = new ListBox {
					BackColor = SystemColors.Window,
					BorderStyle = BorderStyle.None,
					Dock = DockStyle.Fill,
				};

				// Content 以 CRLF 分隔，每行作为列表框中的一项。
				string content = item.Content ?? string.Empty;
				foreach (string line in content.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None)) {
					if (line.Length > 0) {
						ListBox.Items.Add(line);
					}
				}

				page.Controls.Add(ListBox);
				tabControl.TabPages.Add(page);

				return page;
			} catch {
				throw;
			}
		}

		/// <summary>
		/// 添加一个页面
		/// </summary>
		/// <param name="tabControl">欲添加的选项卡组</param>
		/// <param name="type">类型，负责判定类型</param>
		/// <param name="item">实际 JSON 数据</param>
		/// <returns></returns>
		private static TabPage AddPage(TabControl tabControl, SubTabPageType type, SubTabInfo item) {
			string typeName = (item.Type ?? string.Empty).Trim();
			return type switch {
				SubTabPageType.Text => AddTextTab(tabControl, item),
				SubTabPageType.RTF => AddRTFTab(tabControl, item),
				SubTabPageType.ListBox => AddListBoxTab(tabControl, item),
				_ => AddTextTab(tabControl, GetTabTitle(item), FormatString("about.tab.unknownType", typeName)),
			};
		}
		#endregion

		#region 翻页按钮

		private void NextButton_Click(object sender, EventArgs e) {
			TabControl.SelectedIndex++;
		}

		private void LastButton_Click(object sender, EventArgs e) {
			TabControl.SelectedIndex--;
		}

		private void TabControl_SelectedIndexChanged(object sender, EventArgs e) {
			if (TabControl.SelectedIndex == 0) {
				LastButton.Enabled = false;
				NextButton.Enabled = true;
			} else if (TabControl.SelectedIndex == 7) {
				NextButton.Enabled = false;
				LastButton.Enabled = true;
			} else {
				NextButton.Enabled = LastButton.Enabled = true; // 注释掉
			}
		}
		#endregion

		#region 各种链接和 URL

		private void open(string url) {
			if (string.IsNullOrWhiteSpace(url)) {
				return;
			}

			try {
				Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
			} catch (Exception ex) {
				MessageBox.Show(this, FormatString("about.link.openError", url, ex.Message),
					GetString("about.link.openFailed"), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void main_GithublinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
			open(PROGRAM_GITHUB);
		}

		private void main_KillBuglinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
			open(PROGRAM_KILL_BUG);
		}

		private void originAuthorWebsitelinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
			open(AUTHOR_WEBSITE);
		}

		private void originAuthorGithublinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
			open(AUTHOR_GITHUB);
		}

		private void originAuthorBilibililinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
			open(AUTHOR_BILIBILI);
		}

		private void main_websiteLinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
			open(PROGRAM_WEBSITE);
		}

		private void rs_link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
			open(currentSoftwareUrl);
		}

		#endregion

		private void About_Load(object sender, EventArgs e) {

		}

		private void label2_Click(object sender, EventArgs e) {

		}
	}

	// software.json 数组中的一项。
	[DataContract]
	internal sealed class SoftwareInfo {
		[DataMember(Name = "title")]
		public string Title { get; set; }

		[DataMember(Name = "version")]
		public string Version { get; set; }

		[DataMember(Name = "url")]
		public string Url { get; set; }

		[DataMember(Name = "tabs")]
		public List<SubTabInfo> Tabs { get; set; }
	}

	// 某个软件的一个标签页。
	[DataContract]
	internal sealed class SubTabInfo {
		[DataMember(Name = "title")]
		public string Title { get; set; }

		[DataMember(Name = "type")]
		public string Type { get; set; }

		[DataMember(Name = "content")]
		public string Content { get; set; }

		// 可选：引用外部文档。相对路径以程序目录为基准，也可写绝对路径。
		// 配置后优先于 content：Text 页读取文本，RTF 页读取 .rtf 文件。
		[DataMember(Name = "file")]
		public string FilePath { get; set; }
	}

	// 译者名单的列表
	[DataContract]
	internal sealed class TranslatorTabLanguageList {
		[DataMember(Name = "LanguageName")]
		public string LanguageName { get; set; }
		[DataMember(Name = "LanguageClass")]
		public string LanguageClass { get; set; }

		[DataMember(Name = "Translators")]
		public List<TranslatorTabInfo> Translators { get; set; }

		
	}

	// 一位译者
	[DataContract]
	internal sealed class TranslatorTabInfo {
		[DataMember(Name = "name")]
		public string Name { get; set; }

		[DataMember(Name = "tabs")]
		public List<SubTabInfo> Tabs { get; set; }


	}


	// 标签页类型：Text、ListBox、RTF。
	internal enum SubTabPageType {
		Text,
		ListBox,
		RTF
	}
}
