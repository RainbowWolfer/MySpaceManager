using System;
using Windows.UI.Xaml.Data;

namespace MySpaceManager.Converters {
	public class TrueFalseValueConverter : IValueConverter {
		public object TrueCondition { get; set; }
		public object FalseCondition { get; set; }

		public object TrueValue { get; set; }
		public object FalseValue { get; set; }

		public object Convert(object value, Type targetType, object parameter, string language) {
			if (value is bool b) {
				if (b) {
					return TrueValue;
				} else {
					return FalseValue;
				}
			}

			if (value.ToString() == TrueCondition.ToString()) {
				return TrueValue;
			} else if (value.ToString() == FalseCondition.ToString()) {
				return FalseValue;
			}

			return value;
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language) {
			throw new NotSupportedException();
		}
	}
}
