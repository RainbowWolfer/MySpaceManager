using MySpaceManager.Helpers;
using MySpaceManager.Models;
using MySpaceManager.Services.Networks;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace MySpaceManager.Views.Pages.SubPagesForQueryUsers {
	public sealed partial class SearchUserSubPage : Page {
		public SearchUserSubPage() {
			this.InitializeComponent();
			NavigationCacheMode = NavigationCacheMode.Required;
		}

		private async void AutoSuggestBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args) {
			string text = args.QueryText;
			if (text.IsBlank()) {
				await new ContentDialog() {
					Style = App.ContentDialogStyle,
					Title = "Warning",
					Content = "Search text cannot be empty",
					CloseButtonText = "Back",
				}.ShowAsync();
				return;
			}

			ViewModel.SearchByName(text);
		}

		private void BanButton_Click(object sender, RoutedEventArgs e) {
			if (sender is not Button button || button.Tag is not User user) {
				return;
			}

		}

		private void AddButton_Click(object sender, RoutedEventArgs e) {
			if (sender is not Button button || button.Tag is not User user) {
				return;
			}

			QueryUsersPage.AddUser(user);
		}
	}

	public class SearchUserSubPageViewModel : BindableBase {
		private bool hasResult;
		private bool isLoading;

		public bool HasResult {
			get => hasResult;
			set => SetProperty(ref hasResult, value);
		}

		public bool IsLoading {
			get => isLoading;
			set => SetProperty(ref isLoading, value);
		}

		public ObservableCollection<User> FoundUsers { get; } = new ObservableCollection<User>();

		public async void SearchByName(string name) {
			IsLoading = true;

			FoundUsers.Clear();
			User[] users = await API.SearchUsersByName(name);

			HasResult = users.IsNotEmpty();

			foreach (User user in users) {
				FoundUsers.Add(user);
			}

			IsLoading = false;
		}

	}
}
