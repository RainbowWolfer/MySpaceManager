using MySpaceManager.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using Windows.Foundation;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace MySpaceManager.Views.Controls {
	public sealed partial class PostsGridView : UserControl {
		public ObservableCollection<Post> Posts { get; } = new();

		public PostsGridView() {
			this.InitializeComponent();
			Posts.CollectionChanged += Posts_CollectionChanged;
		}

		private void Posts_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
			if (e.Action == NotifyCollectionChangedAction.Reset) {
				TempGrid.Children.Clear();
				MainGrid.Children.Clear();
			} else if (e.Action == NotifyCollectionChangedAction.Add) {
				foreach (Post post in e.NewItems.Cast<Post>()) {
					AddPost(post);
				}
			} else if (e.Action == NotifyCollectionChangedAction.Remove) {
				TempGrid.Children.Clear();
				List<PostView> views = new();
				foreach (Post post in e.OldItems.Cast<Post>()) {
					foreach (PostView view in MainGrid.Children.Cast<PostView>()) {
						if (view.Post == post) {
							views.Add(view);
						}
					}
				}
				foreach (PostView view in views) {
					MainGrid.Children.Remove(view);
				}
			} else {
				throw new NotSupportedException();
			}
		}

		private void AddPost(Post post) {
			PostView view = new(post) {
				Margin = new Thickness(5),
			};
			view.OnPostDeleted += () => {
				Posts.Remove(post);
			};

			TempGrid.Children.Add(view);

			view.UpdateLayout();
			TempGrid.Measure(new Size(400, double.PositiveInfinity));

			Size size = view.DesiredSize;

			double h = size.Height / 50;
			int h2 = (int)Math.Ceiling(h);

			VariableSizedWrapGrid.SetRowSpan(view, h2);

			TempGrid.Children.Remove(view);
			MainGrid.Children.Add(view);
		}


	}
}
