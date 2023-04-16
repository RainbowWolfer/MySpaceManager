using MySpaceManager.Helpers;
using MySpaceManager.Models;
using MySpaceManager.Services.Networks;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows.Input;
using Windows.UI.Xaml.Controls;


namespace MySpaceManager.Views.Controls {
	public sealed partial class PostView : UserControl {
		public event Action OnPostDeleted;
		public Post Post { get; }
		public PostView(Post post) {
			this.InitializeComponent();
			Post = post;
			ViewModel.OnPostDeleted += () => OnPostDeleted?.Invoke();
			ViewModel.Initialize(post);
		}
	}

	public class PostViewModel : BindableBase {
		public event Action OnPostDeleted;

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
		private string[] tags;

		private bool isRepost;
		private string reposterUsername;
		private int overallScore;
		private int commentCount;
		private int repostCount;
		private string publishDateTime;
		private string publisherEmail;
		private string publisherUserName;
		private string reposterEmail;
		private string reposterAvatarURL;
		private string publisherAvatarURL;

		public bool IsRepost {
			get => isRepost;
			set => SetProperty(ref isRepost, value);
		}

		public string ReposterAvatarURL {
			get => reposterAvatarURL;
			set => SetProperty(ref reposterAvatarURL, value);
		}

		public string ReposterID { get; set; }
		public string ReposterUsername {
			get => reposterUsername;
			set => SetProperty(ref reposterUsername, value);
		}

		public string ReposterEmail {
			get => reposterEmail;
			set => SetProperty(ref reposterEmail, value);
		}

		public string RepostText {
			get => repostText;
			set => SetProperty(ref repostText, value);
		}

		public string PublisherAvatarURL {
			get => publisherAvatarURL;
			set => SetProperty(ref publisherAvatarURL, value);
		}
		public string PublisherID { get; set; }
		public string PublisherUserName {
			get => publisherUserName;
			set => SetProperty(ref publisherUserName, value);
		}
		public string PublisherEmail {
			get => publisherEmail;
			set => SetProperty(ref publisherEmail, value);
		}
		public string PublishDateTime {
			get => publishDateTime;
			set => SetProperty(ref publishDateTime, value);
		}

		public string ContentText {
			get => contentText;
			set => SetProperty(ref contentText, value);
		}

		public int RepostCount {
			get => repostCount;
			set => SetProperty(ref repostCount, value);
		}
		public int CommentCount {
			get => commentCount;
			set => SetProperty(ref commentCount, value);
		}
		public int OverallScore {
			get => overallScore;
			set => SetProperty(ref overallScore, value);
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

		public string[] Tags {
			get => tags;
			set => SetProperty(ref tags, value);
		}

		public Post Post { get; private set; }

		public ICommand OpenImageCommand => new DelegateCommand<object>(OpenImage);
		public ICommand OpenReposterCommand => new DelegateCommand(OpenReposter);
		public ICommand OpenPublisherCommand => new DelegateCommand(OpenPublisher);

		public ICommand ShowRepostsCommand => new DelegateCommand(ShowReposts);
		public ICommand ShowCommentsCommand => new DelegateCommand(ShowComments);
		public ICommand ShowScoresCommand => new DelegateCommand(ShowScores);

		public ICommand DeletePostCommand => new DelegateCommand(DeletePost);

		private async void DeletePost() {
			if (await new ContentDialog() {
				Style = App.ContentDialogStyle,
				Title = "Warning",
				PrimaryButtonText = "Yes",
				CloseButtonText = "No",
				Content = "Are you sure to delete this post?",
			}.ShowAsync() != ContentDialogResult.Primary) {
				return;
			}
			OnPostDeleted?.Invoke();
			await API.DeletePost(Post.ID);
		}

		private async void ShowReposts() {
			await new ContentDialog() {
				Style = App.ContentDialogStyle,
				CloseButtonText = "Back",
				Title = "Reposts",
				Content = new RepostsListView(Post.ReadID()),
			}.ShowAsync();
		}

		private async void ShowComments() {
			await new ContentDialog() {
				Style = App.ContentDialogStyle,
				CloseButtonText = "Back",
				Title = "Comments",
				Content = new CommentsListView(Post.ReadID()),
			}.ShowAsync();
		}

		private async void ShowScores() {
			await new ContentDialog() {
				Style = App.ContentDialogStyle,
				CloseButtonText = "Back",
				Title = "Scores",
				Content = new ScoresListView(Post.ReadID()),
			}.ShowAsync();
		}

		private void OpenReposter() {
			OpenUser(ReposterID);
		}

		private void OpenPublisher() {
			OpenUser(PublisherID);
		}

		private async void OpenUser(string id) {
			ContentDialog dialog = new() {
				Style = App.ContentDialogStyle,
				CloseButtonText = "Back",
			};
			dialog.Content = new UserViewer(id, dialog);
			await dialog.ShowAsync();
		}

		private async void OpenImage(object tag) {
			if (int.TryParse(tag.ToString(), out int index)) {
				ContentDialog dialog = new() {
					Style = App.ContentDialogStyle,
					Title = "Images",
					CloseButtonText = "Back",
					Content = new ImagesViewer(index, URL_Image1, URL_Image2, URL_Image3, URL_Image4, URL_Image5, URL_Image6, URL_Image7, URL_Image8, URL_Image9),
				};
				dialog.Resources["ContentDialogMaxWidth"] = 1000;
				await dialog.ShowAsync();
			}
		}

		private void OnImageUpdated() {
			ShowImageRow1 = URL_Image1.IsNotBlank() || URL_Image2.IsNotBlank() || URL_Image3.IsNotBlank();
			ShowImageRow2 = URL_Image4.IsNotBlank() || URL_Image5.IsNotBlank() || URL_Image6.IsNotBlank();
			ShowImageRow3 = URL_Image7.IsNotBlank() || URL_Image8.IsNotBlank() || URL_Image9.IsNotBlank();
		}

		public void Initialize(Post post) {
			Post = post;
			IsRepost = post.IsRepost;
			if (IsRepost) {
				ReposterID = post.PublisherID;
				ReposterUsername = post.PublisherUsername;
				ReposterEmail = post.PublisherEmail;
				ReposterAvatarURL = API.GetUserAvatarURL(post.PublisherID);

				RepostText = post.TextContent;

				Post origin = post.GetOriginPost();
				PublishDateTime = origin.PublishDate.ToTime();
				ContentText = origin.TextContent;
			} else {
				PublishDateTime = post.PublishDate.ToTime();
				ContentText = post.TextContent;
			}

			User user = post.ReadUser();
			PublisherID = post.PublisherID;
			PublisherEmail = user.Email;
			PublisherUserName = user.Username;
			PublisherAvatarURL = API.GetUserAvatarURL(user.ID);

			RepostCount = post.ReadReposts();
			CommentCount = post.ReadComments();
			OverallScore = post.ReadUpvotes() - post.ReadDownvotes();

			Tags = post.ReadTags().Split(',').Where(x => x.IsNotBlank()).ToArray();

			for (int i = 0; i < post.ImagesCount; i++) {
				string url = $@"http://43.139.126.11:4500/post/images?id={post.ReadID()}&index={i}";
				SetImage(i, url);
			}
		}

		public PostViewModel() {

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
