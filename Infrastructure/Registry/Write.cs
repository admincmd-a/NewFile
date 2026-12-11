using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using System.Windows.Forms;

namespace NewFile__.Infrastructure.Registry {
	internal class Write {
		#region 枚举
		/// <summary>
		/// <seealso cref="SetBooleanValue"/> Function 的 返回值
		/// </summary>
		internal enum RegistryBooleanValueWriteResult {
			/// <summary>
			/// 成功
			/// </summary>
			Success,
			/// <summary>
			/// 发生异常
			/// </summary>
			Exception,
			/// <summary>
			/// NULL: 没有东西
			/// </summary>
			Unknown

		}
		#endregion


		/// <summary>
		/// 把 CheckBox 的状态以 DWORD 写入注册表：FALSE = 0，TRUE = 1。
		/// </summary>
		public static void SetCheckBoxValue(RegistryKey key, System.Windows.Forms.CheckBox checkBox) {
			key.SetValue(checkBox.Name, checkBox.Checked ? 1 : 0, RegistryValueKind.DWord);
		}

		/// <summary>
		/// 写入布尔值
		/// </summary>
		/// <param name="key">预写入的键</param>
		/// <param name="name">名称</param>
		/// <param name="value">值</param>
		/// <param name="message">若成功，为写入注册表的实际值(.ToString())；若失败，为错误消息(.ToString())</param>
		/// <returns>FUNCTION 运行状态</returns>
		public static RegistryBooleanValueWriteResult SetBooleanValue
		(RegistryKey key, string name, bool value, out string message) {
			int regValue = value ? 1 : 0;

			try {
				key.SetValue(name, regValue, RegistryValueKind.DWord);
			} catch (Exception error) {
				message = error.ToString();
				return RegistryBooleanValueWriteResult.Exception;
			}

			message = regValue.ToString();
			return RegistryBooleanValueWriteResult.Success;
		}

		/// <summary>
		/// <seealso cref="SetBooleanValue"/> 的包装
		/// </summary>
		/// <param name="key">键</param>
		/// <param name="name">名称</param>
		/// <param name="value">值</param>
		/// <returns>运行成功了吗？</returns>
		public static bool TrySetBooleanValue(RegistryKey key, string name, bool value) {
			var result = SetBooleanValue(key, name, value, out _);
			return result == RegistryBooleanValueWriteResult.Success;
		}
	}
}
