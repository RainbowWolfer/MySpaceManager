using MySpaceManager.Helpers;
using MySpaceManager.Models;
using MySpaceManager.Services.Locals;
using MySpaceManager.Services.Networks;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
	public sealed partial class LoginPage : Page {
		public LoginPage() {
			this.InitializeComponent();
		}
	}

	public class LoginPageViewModel : BindableBase {
		private bool isLoading;
		private string username;
		private string password;

		public bool IsLoading {
			get => isLoading;
			set => SetProperty(ref isLoading, value);
		}

		public string Username {
			get => username;
			set => SetProperty(ref username, value);
		}
		public string Password {
			get => password;
			set => SetProperty(ref password, value);
		}

		public ICommand LoginCommand => new DelegateCommand(Login);

		private async void Login() {
			if (Username.IsBlank() || Password.IsBlank()) {
				await new ContentDialog() {
					Style = App.ContentDialogStyle,
					Title = "Warning",
					CloseButtonText = "Back",
					Content = "Username and password cannot be empty",
				}.ShowAsync();
				return;
			}

			IsLoading = true;
			try {
				Manager result = await API.Login(Username, Password) ?? throw new ArgumentNullException();
				try {
					App.LocalSettings.Username = result.Username;
					App.LocalSettings.Password = result.Password;
					await Local.SaveSettings(App.LocalSettings);
				} catch (Exception ex) {
					Debug.WriteLine(ex);
				}
			} catch (Exception ex) {
				Debug.WriteLine(ex);
				await new ContentDialog() {
					Style = App.ContentDialogStyle,
					Title = "Login Failed",
					CloseButtonText = "Back",
					Content = "Username or password is incorrect",
				}.ShowAsync();
				return;
			} finally {
				IsLoading = false;
			}


			MainPage.NavigateFromLoginToManagerPage();
		}
	}
}
