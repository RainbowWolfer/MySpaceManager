using MySpaceManager.Models;
using MySpaceManager.Services.Networks;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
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

		private bool isLoadingPosts;
		private User user;
		private bool isLoadingFollowers;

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

		private async void OnUserChanged() {
			OnClear?.Invoke();
			IsLoadingPosts = true;
			IsLoadingFollowers = true;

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
