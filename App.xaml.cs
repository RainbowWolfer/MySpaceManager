using MySpaceManager.Models;
using MySpaceManager.Services.Locals;
using MySpaceManager.Views.Pages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

namespace MySpaceManager {
	public sealed partial class App : Application {
		public static LocalSettings LocalSettings { get; private set; }
		public static Style ContentDialogStyle => Current.Resources["DefaultContentDialogStyle"] as Style;

		public App() {
			this.InitializeComponent();
			this.Suspending += OnSuspending;
		}

		protected override async void OnLaunched(LaunchActivatedEventArgs e) {
			if (Window.Current.Content is not Frame rootFrame) {
				rootFrame = new Frame();

				rootFrame.NavigationFailed += OnNavigationFailed;

				if (e.PreviousExecutionState == ApplicationExecutionState.Terminated) {
					//TODO: Load state from previously suspended application
				}

				Window.Current.Content = rootFrame;
			}

			if (e.PrelaunchActivated == false) {
				if (rootFrame.Content == null) {
					rootFrame.Navigate(typeof(WelcomePage), e.Arguments);
				}
				Window.Current.Activate();
			}

			LocalSettings = await Local.Initialize();

			rootFrame.Navigate(typeof(MainPage), e.Arguments);
		}

		private void OnNavigationFailed(object sender, NavigationFailedEventArgs e) {
			throw new Exception("Failed to load Page " + e.SourcePageType.FullName);
		}

		private void OnSuspending(object sender, SuspendingEventArgs e) {
			SuspendingDeferral deferral = e.SuspendingOperation.GetDeferral();
			//TODO: Save application state and stop any background activity
			deferral.Complete();
		}
	}
}
