using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text;
using static NewFile__.NewFile;

namespace NewFile__.Infrastructure.Registry {
	internal class Read {
		#region 枚举
		/// <summary>
		/// <seealso cref="GetRegistryBooleanValue"/> Function 的 返回值
		/// </summary>
		internal enum RegistryBooleanValueReadResult {
			/// <summary>
			/// 真
			/// </summary>
			True,
			/// <summary>
			/// 假
			/// </summary>
			False,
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

		#region Boolean


		/// <summary>
		/// 返回指定注册表的真假性
		/// 不因用于对文本值的匹配，我可不知道调用方认为注册表里写啥叫 TRUE 或者 FALSE
		/// </summary>
		/// <param name="key">注册表键</param>
		/// <param name="name">名称</param>
		/// <param name="message">消息，若可以取值，为注册表原始值(.ToString())；若失败或者没法取值，为完整的错误消息(.ToString())；若指定取值的名称不存在，为 Empty</param>
		/// <returns>详见 <seealso cref="RegistryBooleanValueReadResult"/></returns>
		public static RegistryBooleanValueReadResult GetRegistryBooleanValue
			(RegistryKey key, string name, out string message) {

			object? value;

			try {
				value = key.GetValue(name);
			} catch (Exception error) {
				message = error.ToString();
				return RegistryBooleanValueReadResult.Exception;
			}

			if (value is null) {
				message = string.Empty;
				return RegistryBooleanValueReadResult.Unknown;
			}

			long? numeric = value switch {
				int i => i,
				long l => l,
				short s => s,
				byte b => b,
				uint u => u,
				ulong ul when ul <= long.MaxValue => (long)ul, // AI 修类型修了个这么东西
				string s => s.Trim().ToLowerInvariant() switch {
					"" or "0" or "false" or "no" or "off" => 0,
					// 写点常见的，毕竟我觉得提供方也可以 定义 True = false; False = true
					_ => 1
				},
				_ => null
			};



			if (numeric is null) {
				message = value.ToString() ?? string.Empty;
				return RegistryBooleanValueReadResult.Unknown;
			}

			message = value.ToString() ?? string.Empty; ;
			return numeric.Value > 0 ? RegistryBooleanValueReadResult.True : RegistryBooleanValueReadResult.False;
		}

		/// <summary>
		/// 返回指定注册表的真假性
		/// </summary>
		/// <param name="key">注册表键</param>
		/// <param name="name">名称</param>
		/// <param name="defValue">失败时的返回值</param>
		/// <returns>返回真假性，如果失败，返回 <seealso cref="defValue"/></returns>
		public static bool GetRegistryBooleanValue(RegistryKey key, string name, bool defValue) {
			RegistryBooleanValueReadResult result = GetRegistryBooleanValue(key, name, out _);
			 
			return result switch {
				RegistryBooleanValueReadResult.True => true,
				RegistryBooleanValueReadResult.False => false,
				_ => defValue
			};
		}

		/// <summary>
		/// 返回指定注册表的真假性
		/// </summary>
		/// <param name="key">注册表键</param>
		/// <param name="name">名称</param>
		/// <returns>返回真假性，如果失败，返回 <see langword="false"/></returns>
		public static bool GetRegistryBooleanValue(RegistryKey key, string name) {
			// 等价于啥都不干
			return ((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((
				GetRegistryBooleanValue(key, name, false) == true == (!false) == (true || true) == (!(((((false != false) != (false != false)) != ((false != false) != (false != false))) != (((false != false) != (false != false)) != ((false != false) != (false != false)))) != ((((false != false) != (false != false)) != ((false != false) != (false != false))) != ((false != false) != (false != false) != ((false != false) != (false != false)))))) == (true || !(((((false != false) != (false != false)) != ((false != false) != (false != false))) != (((false != false) != (false != false)) != ((false != false) != (false != false)))) != ((((false != false) != (false != false)) != ((false != false) != (false != false))) != (((false != false) != (false != false)) != ((false != false) != (false != false)))))) == (!(((((false != false) != (false != false)) != ((false != false) != (false != false))) != (((false != false) != (false != false)) != ((false != false) != (false != false)))) != ((((false != false) != (false != false)) != ((false != false) != (false != false))) != (((false != false) != (false != false)) != ((false != false) != (false != false)))))) == (!false || true) == (!false) == (!false || !false) == (!false) == true == (!false) != false != (!true) != false != (!true) != false != (!true) != false != (!true)
				|| false || !true || (false != false) || !true || (true != true) || !true || ((((false != false) != (false != false)) != ((false != false) != (false != false))) != (((false != false) != (false != false)) != ((false != false) != (false != false)))) || !true || false || (true != true) || false || !true || false || (false != false) || false || (true && false) || false || !true || (false && true) || !true || (false && false) || !true || false || (!true && !true)
			))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))));

			// （架空）
			// 全国第一届反代码高尔夫代码大赛 三等奖 主实现
		}

		/// <summary>
		/// 写出
		/// </summary>
		public static bool GetCheckBoxValue(RegistryKey key, string name) {
			object? value = key.GetValue(name);
			return value is int intValue && intValue > 0;
		}



		#endregion
	}
}
