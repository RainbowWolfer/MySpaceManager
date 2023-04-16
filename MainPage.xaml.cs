using Microsoft.UI.Xaml.Controls;
using MySpaceManager.Models;
using MySpaceManager.Views.Pages;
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
using Windows.UI.Text;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Navigation;
using static System.Net.Mime.MediaTypeNames;
using NavigationView = Microsoft.UI.Xaml.Controls.NavigationView;
using NavigationViewBackRequestedEventArgs = Microsoft.UI.Xaml.Controls.NavigationViewBackRequestedEventArgs;
using NavigationViewItem = Microsoft.UI.Xaml.Controls.NavigationViewItem;
using NavigationViewItemInvokedEventArgs = Microsoft.UI.Xaml.Controls.NavigationViewItemInvokedEventArgs;
using SymbolIconSource = Microsoft.UI.Xaml.Controls.SymbolIconSource;


namespace MySpaceManager {
	public sealed partial class MainPage : Page {
		public static MainPage Instance { get; private set; }

		public readonly string ITEM_HOME = "Home";
		public readonly string ITEM_USER = "Query Users";
		public readonly string ITEM_MANAGER = "Manager";

		public MainPage() {
			Instance = this;
			this.InitializeComponent();

			NavigateToHome();
		}

		private void MainNavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args) {
			if (args.IsSettingsInvoked) {
				MainFrame.Navigate(typeof(SettingsPage), null, args.RecommendedNavigationTransitionInfo);
			} else {
				NavigationViewItem item = (NavigationViewItem)args.InvokedItemContainer;
				string tag = item.Tag.ToString();
				Type targetType;
				if (tag == ITEM_HOME) {
					targetType = typeof(HomePage);
				} else if (tag == ITEM_USER) {
					targetType = typeof(QueryUsersPage);
				} else if (tag == ITEM_MANAGER) {
					if (App.LocalSettings.HasUser()) {
						targetType = typeof(ManagerPage);
					} else {
						targetType = typeof(LoginPage);
					}
				} else {
					throw new ArgumentException();
				}
				MainFrame.Navigate(targetType, null, args.RecommendedNavigationTransitionInfo);
			}
		}

		public static void NavigateToHome() {
			if (Instance == null) {
				return;
			}
			Instance.MainFrame.Navigate(typeof(HomePage), null, new EntranceNavigationTransitionInfo());
			(Instance.MainNavigationView.MenuItems[0] as NavigationViewItem).IsSelected = true;
		}

		public static void NavigateToUser(User user) {
			if (Instance == null) {
				return;
			}
			Instance.MainFrame.Navigate(typeof(QueryUsersPage), user, new EntranceNavigationTransitionInfo());
			(Instance.MainNavigationView.MenuItems[1] as NavigationViewItem).IsSelected = true;
		}

		public static void NavigateFromLoginToManagerPage() {
			if (Instance == null) {
				return;
			}
			Instance.MainFrame.BackStack.RemoveAt(Instance.MainFrame.BackStack.Count - 1);
			Instance.MainFrame.Navigate(typeof(ManagerPage), null, new EntranceNavigationTransitionInfo());
		}

		public static void NavigateFromManagerToLoginPage() {
			if (Instance == null) {
				return;
			}
			Instance.MainFrame.BackStack.RemoveAt(Instance.MainFrame.BackStack.Count - 1);
			Instance.MainFrame.Navigate(typeof(LoginPage), null, new EntranceNavigationTransitionInfo());
		}

		private void MainNavigationView_BackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args) {
			if (!MainFrame.CanGoBack) {
				return;
			}
			MainFrame.GoBack();
		}

		private void MainFrame_Navigated(object sender, NavigationEventArgs e) {
			MainNavigationView.IsBackEnabled = MainFrame.CanGoBack;
		}
	}


	public class MainPageViewModel : BindableBase {
		private string managerAvatarURL = "/Resources/Images/DefaultAvatar.png";

		public string ManagerAvatarURL {
			get => managerAvatarURL;
			set => SetProperty(ref managerAvatarURL, value);
		}
	}
}
