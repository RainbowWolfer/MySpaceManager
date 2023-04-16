using MySpaceManager.Models;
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

namespace MySpaceManager.Views.Controls {
	public sealed partial class UserViewer : UserControl {
		public UserViewer(string id, ContentDialog dialog) {
			this.InitializeComponent();
			ViewModel.LoadUser(id);
			ViewModel.CloseDialog += dialog.Hide;
		}
	}

	public class UserViewerViewModel : BindableBase {
		public event Action CloseDialog;

		private User user;
		private bool isLoading;
		private bool isBanned;

		public User User {
			get => user;
			set => SetProperty(ref user, value);
		}

		public bool IsLoading {
			get => isLoading;
			set => SetProperty(ref isLoading, value);
		}

		public bool IsBanned {
			get => isBanned;
			set => SetProperty(ref isBanned, value, SetBanned);
		}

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

		public ICommand ShowDetailCommand => new DelegateCommand(ShowDetail);

		public async void LoadUser(string id) {
			IsLoading = true;
			try {
				User user = await API.GetUserByID(id);
				isBanned = user.IsBanned;
				RaisePropertyChanged(nameof(IsBanned));

				if (user != null) {
					User = user;
				}
			} finally {
				IsLoading = false;
			}
		}

		private void ShowDetail() {
			MainPage.NavigateToUser(User);
			CloseDialog?.Invoke();
		}

	}
}
