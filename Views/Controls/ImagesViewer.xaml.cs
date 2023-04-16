using MySpaceManager.Helpers;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows.Input;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Graphics.Imaging;
using Windows.Storage.Pickers;
using Windows.Storage.Streams;
using Windows.Storage;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;

namespace MySpaceManager.Views.Controls {
	public sealed partial class ImagesViewer : UserControl {
		public ImagesViewer(int index, params string[] urls) {
			this.InitializeComponent();
			ViewModel.Initialize(index, urls);
		}

		private void MenuFlyoutItem_Click(object sender, RoutedEventArgs e) {
			for (int i = 0; i < ImagesFlipView.Items.Count; i++) {
				FlipViewItem item = (FlipViewItem)ImagesFlipView.ContainerFromIndex(i);
				Image image = (Image)item.ContentTemplateRoot;
				BitmapSource source = (BitmapSource)image.Source;

				//SaveSoftwareBitmapToFile(source,null);
			}

		}

		//private async void Button_Tapped(object sender, TappedRoutedEventArgs e) {
		//	RenderTargetBitmap _bitmap = new();
		//	await _bitmap.RenderAsync(myImageSource);    //-----> This is my ImageControl.

		//	FileSavePicker savePicker = new() {
		//		SuggestedStartLocation = PickerLocationId.PicturesLibrary,
		//	};
		//	savePicker.FileTypeChoices.Add("Image", new List<string>() { ".jpg" });
		//	savePicker.SuggestedFileName = "Card" + DateTime.Now.ToString("yyyyMMddhhmmss");
		//	StorageFile saveFile = await savePicker.PickSaveFileAsync();
		//	if (saveFile == null)
		//		return;

		//	IBuffer pixels = await _bitmap.GetPixelsAsync();
		//	using IRandomAccessStream stream = await saveFile.OpenAsync(FileAccessMode.ReadWrite);
		//	BitmapEncoder encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.JpegEncoderId, stream);
		//	byte[] bytes = pixels.ToArray();
		//	encoder.SetPixelData(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Ignore, (uint)_bitmap.PixelWidth, (uint)_bitmap.PixelHeight, 200, 200, bytes);

		//	await encoder.FlushAsync();
		//}
		private async void SaveSoftwareBitmapToFile(SoftwareBitmap softwareBitmap, StorageFile outputFile) {
			using IRandomAccessStream stream = await outputFile.OpenAsync(FileAccessMode.ReadWrite);
			// Create an encoder with the desired format
			BitmapEncoder encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.JpegEncoderId, stream);

			// Set the software bitmap
			encoder.SetSoftwareBitmap(softwareBitmap);

			// Set additional encoding parameters, if needed
			encoder.BitmapTransform.ScaledWidth = 320;
			encoder.BitmapTransform.ScaledHeight = 240;
			encoder.BitmapTransform.Rotation = BitmapRotation.Clockwise90Degrees;
			encoder.BitmapTransform.InterpolationMode = BitmapInterpolationMode.Fant;
			encoder.IsThumbnailGenerated = true;

			try {
				await encoder.FlushAsync();
			} catch (Exception err) {
				const int WINCODEC_ERR_UNSUPPORTEDOPERATION = unchecked((int)0x88982F81);
				switch (err.HResult) {
					case WINCODEC_ERR_UNSUPPORTEDOPERATION:
						// If the encoder does not support writing a thumbnail, then try again
						// but disable thumbnail generation.
						encoder.IsThumbnailGenerated = false;
						break;
					default:
						throw;
				}
			}

			if (encoder.IsThumbnailGenerated == false) {
				await encoder.FlushAsync();
			}
		}
	}

	public class ImagesViewerViewModel : BindableBase {
		private int selectedIndex;
		private string[] imagesURls;

		public int SelectedIndex {
			get => selectedIndex;
			set => SetProperty(ref selectedIndex, value);
		}

		public string[] ImagesURls {
			get => imagesURls;
			set => SetProperty(ref imagesURls, value);
		}

		public void Initialize(int index, string[] urls) {
			SelectedIndex = index - 1;
			ImagesURls = urls.Where(x => x.IsNotBlank()).ToArray();
		}

	}
}
