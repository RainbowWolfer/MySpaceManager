using MySpaceManager.Services.Networks;
using System;
using Windows.UI.Xaml.Data;

namespace MySpaceManager.Converters {
	public class IDToAvatarURLConverter : IValueConverter {
		public object Convert(object value, Type targetType, object parameter, string language) {
			if (value is string str) {
				return API.GetUserAvatarURL(str);
			}
			return value;
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language) {
			throw new NotSupportedException();
		}
	}
}
