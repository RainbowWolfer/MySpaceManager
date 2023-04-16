using MySpaceManager.Models;
using MySpaceManager.Services.Networks;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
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

namespace MySpaceManager.Views.Pages.SubPagesForQueryUsers {
	public sealed partial class UserDetailSubPage : Page {

		public UserDetailSubPage() {
			this.InitializeComponent();

			ViewModel.OnClear += PostsView.Posts.Clear;
			ViewModel.OnPostAdd += PostsView.Posts.Add;
		}

		protected override void OnNavigatedTo(NavigationEventArgs e) {
			base.OnNavigatedTo(e);
			if (e.Parameter is User user) {
				ViewModel.User = user;
			}
		}

	}

	public class UserDetailSubPageViewModel : BindableBase {
		public event Action<Post> OnPostAdd;
		public event Action OnClear;

		private User user;
		private bool isLoadingPosts;
		private bool isLoadingFollowers;
		private bool isBanned;

		public bool IsLoadingPosts {
			get => isLoadingPosts;
			set => SetProperty(ref isLoadingPosts, value);
		}

		public bool IsLoadingFollowers {
			get => isLoadingFollowers;
			set => SetProperty(ref isLoadingFollowers, value);
		}

		public ObservableCollection<User> Followers { get; } = new();

		public User User {
			get => user;
			set => SetProperty(ref user, value, OnUserChanged);
		}

		public bool IsBanned {
			get => isBanned;
			set => SetProperty(ref isBanned, value, SetBanned);
		}

		public ICommand RefreshCommane => new DelegateCommand(Refresh);

		private async void SetBanned() {
			User.Banned = IsBanned ? 1 : null;
			if (IsBanned) {
				//ban
				await API.BanUser(User.ID, true);
			} else {
				//unban
				await API.BanUser(User.ID, false);
			}
		}

		private async void Refresh() {
			User = await API.GetUserByID(User.ID);
			OnUserChanged();
		}

		private async void OnUserChanged() {
			OnClear?.Invoke();
			IsLoadingPosts = true;
			IsLoadingFollowers = true;

			isBanned = User.IsBanned;
			RaisePropertyChanged(nameof(IsBanned));

			try {
				Post[] posts = await API.GetPostsByUserID(user.ID);
				foreach (Post item in posts) {
					OnPostAdd?.Invoke(item);
				}
			} catch (Exception ex) {
				Debug.WriteLine(ex);
			} finally {
				IsLoadingPosts = false;
			}

			Followers.Clear();
			try {
				User[] users = await API.GetFollowersByUserID(user.ID);
				foreach (User user in users) {
					Followers.Add(user);
				}
			} catch (Exception ex) {
				Debug.WriteLine(ex);
			} finally {
				IsLoadingFollowers = false;
			}
		}
	}
}
