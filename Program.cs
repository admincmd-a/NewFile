using Microsoft.Win32;


namespace NewFile__ {
	

	 internal static class Program {
		


		/// <summary>
		///  The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() {
			// To customize application configuration such as set high DPI settings or default font,
			// see https://aka.ms/applicationconfiguration.
			ApplicationConfiguration.Initialize();

			Application.EnableVisualStyles();

			// 设置自动颜色格式
			Application.SetColorMode(SystemColorMode.System);
			Application.Run(new newFile());
		}
	}
}