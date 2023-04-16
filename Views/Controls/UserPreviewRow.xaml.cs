using MySpaceManager.Models;
using Prism.Mvvm;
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
	public sealed partial class UserPreviewRow : UserControl {
		public User User {
			get => (User)GetValue(UserProperty);
			set => SetValue(UserProperty, value);
		}

		public static readonly DependencyProperty UserProperty = DependencyProperty.Register(
			nameof(User),
			typeof(User),
			typeof(UserPreviewRow),
			new PropertyMetadata(null, OnUserChanged)
		);

		private static void OnUserChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
			if (d is UserPreviewRow view) {
				view.ViewModel.User = (User)e.NewValue;
			}
		}

		public UserPreviewRow() {
			this.InitializeComponent();
		}
	}

	public class UserPreviewRowViewModel : BindableBase {
		private User user;

		public User User {
			get => user;
			set => SetProperty(ref user, value);
		}


	}
}
