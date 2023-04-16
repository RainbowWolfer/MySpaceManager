using MySpaceManager.Helpers;
using MySpaceManager.Models;
using MySpaceManager.Services.Networks;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
	public sealed partial class CommentsListView : UserControl {
		public CommentsListView(string postID) {
			this.InitializeComponent();
			ViewModel.Load(postID);
		}
	}

	public class CommentsListViewModel : BindableBase {
		private bool isLoading;
		private bool hasResult;

		public ObservableCollection<Comment> Comments { get; } = new ObservableCollection<Comment>();

		public bool IsLoading {
			get => isLoading;
			set => SetProperty(ref isLoading, value);
		}
		public bool HasResult {
			get => hasResult;
			set => SetProperty(ref hasResult, value);
		}

		public async void Load(string postID) {
			IsLoading = true;
			try {
				Comment[] comments = await API.GetCommentsByPostID(postID);
				HasResult = comments.IsNotEmpty();
				foreach (Comment item in comments) {
					Comments.Add(item);
				}
			} finally {
				IsLoading = false;
			}
		}
	}
}
