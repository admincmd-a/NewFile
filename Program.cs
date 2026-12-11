using System.Diagnostics;
using System.Globalization;

namespace NewFile__ {
	

	 internal static class Program {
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
			Application.EnableVisualStyles();

			// 设置自动颜色格式
			Application.SetColorMode(SystemColorMode.System);
			if (args.Length > 0) {
				//Application.Run(new newFile());
				Environment.ExitCode = newFile_.Run(args);
			} else {
				Application.Run(new configWindow());
			}
			
		}
	}
}