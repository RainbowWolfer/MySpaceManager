using MySpaceManager.Models;
using MySpaceManager.Services.Networks;
using MySpaceManager.Views.Controls;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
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
	public sealed partial class HomePage : Page {
		public HomePage() {
			this.InitializeComponent();
			NavigationCacheMode = NavigationCacheMode.Required;

			ViewModel.OnClear += PostsView.Posts.Clear;
			ViewModel.OnPostAdd += PostsView.Posts.Add;

			Initialize();
		}

		private async void Initialize() {
			await ViewModel.Load();
		}
	}

	public class HomePageViewModel : BindableBase {
		public event Action<Post> OnPostAdd;
		public event Action OnClear;

		private bool isLoading;

		public bool IsLoading {
			get => isLoading;
			set => SetProperty(ref isLoading, value);
		}


		public ICommand RefreshCommand => new DelegateCommand(Refresh);


		private async void Refresh() {
			await Load();
		}


		public async Task Load() {
			OnClear?.Invoke();
			IsLoading = true;
			try {
				Post[] posts = await API.GetPosts();
				foreach (Post item in posts) {
					OnPostAdd?.Invoke(item);
				}
			} catch (Exception ex) {
				Debug.WriteLine(ex);
			} finally {
				IsLoading = false;
			}
		}
	}
}
