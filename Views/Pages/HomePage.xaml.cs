using MySpaceManager.Views.Controls;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using Windows.UI.Xaml.Navigation;

namespace MySpaceManager.Views.Pages {
	public sealed partial class HomePage : Page {
		public HomePage() {
			this.InitializeComponent();

			MainGrid.Children.Clear();

			Test();
		}

		private async void Test() {
			while (true) {
				await Task.Delay(1000);

				if (!ViewModel.IsCheckTest) {
					continue;
				}

				PostView view = new() {
					Margin = new Thickness(5),
				};

				TempGrid.Children.Add(view);

				view.UpdateLayout();
				TempGrid.Measure(new Size(400, double.PositiveInfinity));

				Size size = view.DesiredSize;

				double h = size.Height / 200;
				int h2 = (int)Math.Ceiling(h);

				Debug.WriteLine(size.Height);

				VariableSizedWrapGrid.SetRowSpan(view, h2);

				TempGrid.Children.Remove(view);
				MainGrid.Children.Add(view);
			}
		}
	}

	public class HomePageViewModel : BindableBase {
		private bool isCheckTest = true;

		public bool IsCheckTest {
			get => isCheckTest;
			set => SetProperty(ref isCheckTest, value);
		}


	}
}
