using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Media;

namespace MySpaceManager.Helpers {
	public static class CommonHelper {
		public static bool IsEmpty<T>(this IEnumerable<T> ie) => ie == null || !ie.Any();
		public static bool IsNotEmpty<T>(this IEnumerable<T> ie) => !ie.IsEmpty();

		public static bool HasOnlyOne<T>(this IEnumerable<T> ie) => ie != null && ie.Count() == 1;

		public static bool IsBlank(this string text) => string.IsNullOrWhiteSpace(text);
		public static bool IsNotBlank(this string text) => !text.IsBlank();

		public static string NotBlankCheck(this string text) => text.IsBlank() ? null : text;

		public static Visibility ToVisibility(this bool b, bool reverse = false) {
			if (reverse) {
				return b ? Visibility.Collapsed : Visibility.Visible;
			} else {
				return b ? Visibility.Visible : Visibility.Collapsed;
			}
		}
		public static SolidColorBrush ToColorBrush(this string hex) {
			return new SolidColorBrush(hex.ToColor());
		}

		public static Color ToColor(this string hex) {
			Color color;
			hex = hex.Replace("#", string.Empty);
			if (hex.Length == 6) {
				byte r = (byte)Convert.ToUInt32(hex.Substring(0, 2), 16);
				byte g = (byte)Convert.ToUInt32(hex.Substring(2, 2), 16);
				byte b = (byte)Convert.ToUInt32(hex.Substring(4, 2), 16);
				color = Color.FromArgb(byte.MaxValue, r, g, b);
			} else if (hex.Length == 8) {
				byte a = (byte)Convert.ToUInt32(hex.Substring(0, 2), 16);
				byte r = (byte)Convert.ToUInt32(hex.Substring(2, 2), 16);
				byte g = (byte)Convert.ToUInt32(hex.Substring(4, 2), 16);
				byte b = (byte)Convert.ToUInt32(hex.Substring(6, 2), 16);
				color = Color.FromArgb(a, r, g, b);
			} else {
				Debug.WriteLine($"COLOR CONVERT ERROR - {hex}");
				return Colors.Black;
			}
			return color;
		}
		public static T Clamp<T>(this T value, T min, T max) where T : IComparable<T> {
			if (value.CompareTo(min) < 0) {
				return min;
			} else if (value.CompareTo(max) > 0) {
				return max;
			} else {
				return value;
			}
		}
		public static Color Lerp(Color a, Color b, double t) {
			t = t.Clamp(0, 1);
			return new Color() {
				R = (byte)(a.R + (b.R - a.R) * t),
				G = (byte)(a.G + (b.G - a.G) * t),
				B = (byte)(a.B + (b.B - a.B) * t),
				A = (byte)(a.A + (b.A - a.A) * t)
			};
		}
		public static void CopyToClipboard(this string text) {
			if (text.IsBlank()) {
				return;
			}
			DataPackage dataPackage = new() {
				RequestedOperation = DataPackageOperation.Copy,
			};
			dataPackage.SetText(text);
			Clipboard.SetContent(dataPackage);
		}

		public static string RandomString(int length) {
			const string chars = "abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
			Random random = new();
			return new string(Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)]).ToArray());
		}

		public static string RandomString(int minLength, int maxLength) {
			Random random = new();
			int length = random.Next(minLength, maxLength);
			return RandomString(length);
		}

		public static string ToDuo(this int number) {
			if (number <= 0) {
				return number.ToString();
			} else if (number < 10) {
				return $"0{number}";
			} else {
				return number.ToString();
			}
		}

		public static string ToTime(this DateTime time) {
			return $"{time.Year}/{time.Month.ToDuo()}/{time.Day.ToDuo()} {time.Hour.ToDuo()}:{time.Minute.ToDuo()}:{time.Second.ToDuo()}";
		}
	}
}
