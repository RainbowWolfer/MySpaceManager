using MySpaceManager.Services.Locals;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows.Input;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

namespace MySpaceManager.Views.Pages {
	public sealed partial class ManagerPage : Page {
		public ManagerPage() {
			this.InitializeComponent();
		}
	}

	public class ManagerPageViewModel : BindableBase {
		private string username;

		public string Username {
			get => username;
			set => SetProperty(ref username, value);
		}

		public ICommand LogoutCommand => new DelegateCommand(Logout);

		public ManagerPageViewModel() {
			Username = App.LocalSettings.Username;
		}

		private async void Logout() {
			App.LocalSettings.Username = string.Empty;
			App.LocalSettings.Password = string.Empty;
			await Local.SaveSettings(App.LocalSettings);

			MainPage.NavigateFromManagerToLoginPage();
		}
	}
}
