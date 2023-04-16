using MySpaceManager.Models;
using MySpaceManager.Views.Controls;
using MySpaceManager.Views.Pages.SubPagesForQueryUsers;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Navigation;
using NavigationView = Microsoft.UI.Xaml.Controls.NavigationView;
using NavigationViewBackRequestedEventArgs = Microsoft.UI.Xaml.Controls.NavigationViewBackRequestedEventArgs;
using NavigationViewItem = Microsoft.UI.Xaml.Controls.NavigationViewItem;
using NavigationViewItemInvokedEventArgs = Microsoft.UI.Xaml.Controls.NavigationViewItemInvokedEventArgs;
using SymbolIconSource = Microsoft.UI.Xaml.Controls.SymbolIconSource;

namespace MySpaceManager.Views.Pages {
	public sealed partial class QueryUsersPage : Page {
		public static QueryUsersPage Instance { get; private set; }
		public readonly string ITEM_SEARCH = "Search";
		public readonly string ITEM_USER = "User";

		public ObservableCollection<User> Users { get; } = new ObservableCollection<User>();

		public QueryUsersPage() {
			Instance = this;
			this.InitializeComponent();
			NavigationCacheMode = NavigationCacheMode.Required;

			Users.CollectionChanged += Users_CollectionChanged;

			MainFrame.Navigate(typeof(SearchUserSubPage), null, new EntranceNavigationTransitionInfo());

			(UsersNavigationView.MenuItems.First() as NavigationViewItem).IsSelected = true;
		}

		private void Users_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
			if (e.Action == NotifyCollectionChangedAction.Add) {
				foreach (User user in e.NewItems.Cast<User>()) {
					UsersNavigationView.MenuItems.Add(new NavigationViewItem() {
						Tag = ITEM_USER,
						Content = new UserPreviewRow() {
							User = user,
						},
						ContextFlyout = UserItemContextMenu(user),
					});
				}
			} else if (e.Action == NotifyCollectionChangedAction.Remove) {
				foreach (User user in e.OldItems.Cast<User>()) {
					List<NavigationViewItem> items = new();
					foreach (NavigationViewItem item in GetMenuItems()) {
						if (item.Tag is string tag && tag == ITEM_USER && item.Content is UserPreviewRow row && row.User == user) {
							items.Add(item);
						}
					}
					foreach (NavigationViewItem item in items) {
						UsersNavigationView.MenuItems.Remove(item);
					}
				}
			} else if (e.Action == NotifyCollectionChangedAction.Reset) {
				List<NavigationViewItem> items = new();
				foreach (NavigationViewItem item in GetMenuItems()) {
					if (item.Tag is string tag && tag == ITEM_USER) {
						items.Add(item);
					}
				}
				foreach (NavigationViewItem item in items) {
					UsersNavigationView.MenuItems.Remove(item);
				}
			} else {
				throw new NotSupportedException();
			}
		}

		private List<NavigationViewItem> GetMenuItems() {
			return UsersNavigationView.MenuItems.Where(x => x is NavigationViewItem).Cast<NavigationViewItem>().ToList();
		}

		private MenuFlyout UserItemContextMenu(User user) {
			MenuFlyout menuFlyout = new();
			MenuFlyoutItem item_delete = new() {
				Text = "Delete",
				Icon = new FontIcon() {
					Glyph = "\uE107",
				}
			};
			item_delete.Click += (s, e) => {
				Users.Remove(user);
			};
			menuFlyout.Items.Add(item_delete);
			return menuFlyout;
		}

		private void TabsNavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args) {
			if (args.InvokedItemContainer is not NavigationViewItem item || item.Tag is not string tag) {
				return;
			}

			if (tag == ITEM_SEARCH) {
				MainFrame.Navigate(typeof(SearchUserSubPage));
			} else if (tag == ITEM_USER && item.Content is UserPreviewRow row) {
				User user = row.User;
				MainFrame.Navigate(typeof(UserDetailSubPage), user);
			}

		}

		protected override void OnNavigatedTo(NavigationEventArgs e) {
			base.OnNavigatedTo(e);
			if (e.Parameter is User user) {
				AddUser(user);
				MainFrame.Navigate(typeof(UserDetailSubPage), user);

				foreach (NavigationViewItem item in GetMenuItems()) {
					if (item.Content is UserPreviewRow row && row.User == user) {
						UsersNavigationView.SelectedItem = item;
						item.IsSelected = true;
						break;
					}
				}
			}
		}

		public static void AddUser(User user) {
			if (Instance == null || user == null) {
				return;
			}
			if (Instance.Users.Contains(user)) {
				return;
			}
			Instance.Users.Add(user);
		}
	}

	public class QueryUsersPageViewModel : BindableBase {

	}
}
