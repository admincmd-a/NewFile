using System.Diagnostics;
using System.Globalization;

namespace NewFile__ {

	

	 internal static class Program {
		//const string CONFIG_WINDOW_ARG = "--config-win";
		//const string MAIN_WINDOW_ARG = "--open";
		//const string NEW_FILE_ARG = "--new";
		//const string HELP_MESSAGE_ARG_1 = "--help";
		//const string HELP_MESSAGE_ARG_2 = "/?";

		/// <summary>
		///  The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main(string[] args) {
			// To customize application configuration such as set high DPI settings or default font,
			// see https://aka.ms/applicationconfiguration.
			ApplicationConfiguration.Initialize();

			// 获取当前系统的语言
			string currentLanguage = CultureInfo.CurrentCulture.Name;
			Thread.CurrentThread.CurrentCulture = new CultureInfo(currentLanguage);
			Thread.CurrentThread.CurrentUICulture = new CultureInfo(currentLanguage);

			// Application.SetHighDpiMode(HighDpiMode.DpiUnaware); // 避开高 DPI 计算
			//Application.EnableVisualStyles();

			// 设置自动颜色格式
			Application.SetColorMode(SystemColorMode.System);

			//if (args.Length == 0) {
			//	Application.Run(new configWindow());
			//	return;
			//}

			//switch (args[1]) {
			//	case (CONFIG_WINDOW_ARG):
			//		Application.Run(new configWindow());
			//		break;
			//	case MAIN_WINDOW_ARG:
			//		break;
			//	case HELP_MESSAGE_ARG_1:
			//	case HELP_MESSAGE_ARG_2:
			//		break;
			//	default:
					
			//		break;
			//}

			if (args.Length > 0) {
				//Application.Run(new newFile());
				//Environment.ExitCode = newFile_.Run(args);
				Environment.ExitCode = NewFile.Run(args);
			} else {
				Application.Run(new configWindow());
			}

			static void HelpMessage() {
				
			}
			
		}
	}
}