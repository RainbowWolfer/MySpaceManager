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
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using NavigationView = Microsoft.UI.Xaml.Controls.NavigationView;
using NavigationViewBackRequestedEventArgs = Microsoft.UI.Xaml.Controls.NavigationViewBackRequestedEventArgs;
using NavigationViewItem = Microsoft.UI.Xaml.Controls.NavigationViewItem;
using NavigationViewItemInvokedEventArgs = Microsoft.UI.Xaml.Controls.NavigationViewItemInvokedEventArgs;
using SymbolIconSource = Microsoft.UI.Xaml.Controls.SymbolIconSource;


namespace MySpaceManager {
	public sealed partial class MainPage : Page {
		public readonly string ITEM_HOME = "Home";

		public MainPage() {
			this.InitializeComponent();
			int s = 1 switch {
				1 => 21,
				_ => throw new NotImplementedException(),
			};
			Debug.WriteLine(ViewModel);
		}

		private void MainNavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args) {
			if (args.IsSettingsInvoked) {

			} else {
				string item = args.InvokedItem.ToString();
				if (item == ITEM_HOME) {
					MainFrame.Navigate(typeof(HomePage), null, args.RecommendedNavigationTransitionInfo);
				}
			}
		}
	}


	public class MainPageViewModel : BindableBase {
		private string text;

		public string Text {
			get => text;
			set => SetProperty(ref text, value);
		}

		public ICommand TestCommand => new DelegateCommand(Test);
		private void Test() {
			Text = DateTime.Now.Ticks.ToString();
		}
	}
}
