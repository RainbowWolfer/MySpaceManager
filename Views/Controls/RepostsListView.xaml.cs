using MySpaceManager.Helpers;
using MySpaceManager.Models;
using MySpaceManager.Models.Records;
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
	public sealed partial class RepostsListView : UserControl {
		public RepostsListView(string postID) {
			this.InitializeComponent();
			ViewModel.Load(postID);
		}
	}

	public class RepostsListViewModel : BindableBase {
		private bool isLoading;
		private bool hasResult;

		public ObservableCollection<RepostRecord> Records { get; } = new();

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
				RepostRecord[] records = await API.GetRepostRecords(postID);
				HasResult = records.IsNotEmpty();

				foreach (RepostRecord item in records) {
					Records.Add(item);
				}
			} finally {
				IsLoading = false;
			}
		}
	}
}
