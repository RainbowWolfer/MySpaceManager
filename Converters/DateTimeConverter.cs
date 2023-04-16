using MySpaceManager.Helpers;
using System;
using Windows.UI.Xaml.Data;

namespace MySpaceManager.Converters {
	public class DateTimeConverter : IValueConverter {
		public object Convert(object value, Type targetType, object parameter, string language) {
			if (value is DateTime dateTime) {
				return dateTime.ToTime();
			}
			return value;
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language) {
			throw new NotSupportedException();
		}
	}
}
