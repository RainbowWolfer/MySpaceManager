using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

namespace MySpaceManager.Views.Controls {
	public sealed partial class BanUserButton : UserControl {

		public string Username {
			get => (string)GetValue(UsernameProperty);
			set => SetValue(UsernameProperty, value);
		}

		public static readonly DependencyProperty UsernameProperty = DependencyProperty.Register(
			nameof(Username),
			typeof(string),
			typeof(BanUserButton),
			new PropertyMetadata(string.Empty)
		);

		public bool IsBanned {
			get => (bool)GetValue(IsBannedProperty);
			set => SetValue(IsBannedProperty, value);
		}

		public static readonly DependencyProperty IsBannedProperty = DependencyProperty.Register(
			nameof(IsBanned),
			typeof(bool),
			typeof(BanUserButton),
			new PropertyMetadata(false)
		);

		public event Action<bool> IsBannedChanged;



		public BanUserButton() {
			this.InitializeComponent();
		}

		private void FlyoutYesButton_Click(object sender, RoutedEventArgs e) {
			BanFlyout.Hide();
			IsBannedChanged?.Invoke(IsBanned);
			IsBanned = !IsBanned;
		}

		private void FlyoutNoButton_Click(object sender, RoutedEventArgs e) {
			BanFlyout.Hide();
		}
	}
}
