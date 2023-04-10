using MySpaceManager.Helpers;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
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
	public sealed partial class PostView : UserControl {
		public PostView() {
			this.InitializeComponent();
		}
	}

	public class PostViewModel : BindableBase {
		private string repostText;
		private string contentText;

		private string url_Image1;
		private string url_Image2;
		private string url_Image3;
		private string url_Image4;
		private string url_Image5;
		private string url_Image6;
		private string url_Image7;
		private string url_Image8;
		private string url_Image9;

		private bool showImageRow1;
		private bool showImageRow2;
		private bool showImageRow3;

		public string RepostText {
			get => repostText;
			set => SetProperty(ref repostText, value);
		}

		public string ContentText {
			get => contentText;
			set => SetProperty(ref contentText, value);
		}

		public string URL_Image1 {
			get => url_Image1;
			set => SetProperty(ref url_Image1, value, OnImageUpdated);
		}
		public string URL_Image2 {
			get => url_Image2;
			set => SetProperty(ref url_Image2, value, OnImageUpdated);
		}
		public string URL_Image3 {
			get => url_Image3;
			set => SetProperty(ref url_Image3, value, OnImageUpdated);
		}
		public string URL_Image4 {
			get => url_Image4;
			set => SetProperty(ref url_Image4, value, OnImageUpdated);
		}
		public string URL_Image5 {
			get => url_Image5;
			set => SetProperty(ref url_Image5, value, OnImageUpdated);
		}
		public string URL_Image6 {
			get => url_Image6;
			set => SetProperty(ref url_Image6, value, OnImageUpdated);
		}
		public string URL_Image7 {
			get => url_Image7;
			set => SetProperty(ref url_Image7, value, OnImageUpdated);
		}
		public string URL_Image8 {
			get => url_Image8;
			set => SetProperty(ref url_Image8, value, OnImageUpdated);
		}
		public string URL_Image9 {
			get => url_Image9;
			set => SetProperty(ref url_Image9, value, OnImageUpdated);
		}

		public bool ShowImageRow1 {
			get => showImageRow1;
			set => SetProperty(ref showImageRow1, value);
		}
		public bool ShowImageRow2 {
			get => showImageRow2;
			set => SetProperty(ref showImageRow2, value);
		}
		public bool ShowImageRow3 {
			get => showImageRow3;
			set => SetProperty(ref showImageRow3, value);
		}

		private void OnImageUpdated() {
			ShowImageRow1 = URL_Image1.IsNotBlank() || URL_Image2.IsNotBlank() || URL_Image3.IsNotBlank();
			ShowImageRow2 = URL_Image4.IsNotBlank() || URL_Image5.IsNotBlank() || URL_Image6.IsNotBlank();
			ShowImageRow3 = URL_Image7.IsNotBlank() || URL_Image8.IsNotBlank() || URL_Image9.IsNotBlank();
		}

		public PostViewModel() {
			RepostText = CommonHelper.RandomString(10, 200);
			ContentText = CommonHelper.RandomString(50, 400);

			string[] imagesUrls = {
				"/Resources/Images/Test1.png", "/Resources/Images/Test2.png", "/Resources/Images/Test3.png",
				"/Resources/Images/Test4.png", "/Resources/Images/Test5.png", "/Resources/Images/Test6.png",
				"/Resources/Images/Test7.jpg", "/Resources/Images/Test8.png", "/Resources/Images/Test9.png",
			};

			Random random = new(DateTime.Now.Millisecond);
			for (int i = 0; i < random.Next(0, 9); i++) {
				string url = imagesUrls[random.Next(0, 8)];
				SetImage(i, url);
			}
		}

		private void SetImage(int index, string url) {
			if (index is >= 0 and <= 8) {
				switch (index) {
					case 0:
						URL_Image1 = url;
						break;
					case 1:
						URL_Image2 = url;
						break;
					case 2:
						URL_Image3 = url;
						break;
					case 3:
						URL_Image4 = url;
						break;
					case 4:
						URL_Image5 = url;
						break;
					case 5:
						URL_Image6 = url;
						break;
					case 6:
						URL_Image7 = url;
						break;
					case 7:
						URL_Image8 = url;
						break;
					case 8:
						URL_Image9 = url;
						break;
					default:
						break;
				}
			}
		}
	}
}
