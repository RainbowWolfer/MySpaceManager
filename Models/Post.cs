using MySpaceManager.Models.Interfaces;
using Newtonsoft.Json;
using System;

namespace MySpaceManager.Models {
	public class Post : IDatabaseID<string> {
		public string ID { get; set; }
		public string PublisherID { get; set; }
		public DateTime PublishDate { get; set; }
		public DateTime EditDate { get; set; }
		public int EditTimes { get; set; }
		public string TextContent { get; set; }
		public bool Deleted { get; set; }
		public int ImagesCount { get; set; }
		public string Tags { get; set; }
		public PostVisibility Visibility { get; set; }
		public PostVisibility Reply { get; set; }
		public bool IsRepost { get; set; }
		public string OriginPostID { get; set; }
		public int Upvotes { get; set; }
		public int Downvotes { get; set; }
		public int Comments { get; set; }
		public int Reposts { get; set; }
		public string PublisherUsername { get; set; }
		public string PublisherEmail { get; set; }
		public string PublisherProfile { get; set; }
		public string OriginUserID { get; set; }
		public string OriginUserUsername { get; set; }
		public string OriginUserEmail { get; set; }
		public string OriginUserProfile { get; set; }
		public DateTime? OriginPublishDate { get; set; }
		public DateTime? OriginEditDate { get; set; }
		public int? OriginEditTimes { get; set; }
		public string OriginTextContent { get; set; }
		public bool? OriginDeleted { get; set; }
		public int? OriginImagesCount { get; set; }
		public string OriginTags { get; set; }
		public PostVisibility? OriginVisibility { get; set; }
		public PostVisibility? OriginReply { get; set; }
		public bool? OriginIsRepost { get; set; }
		public string OriginOriginPostID { get; set; }
		public int? OriginUpvotes { get; set; }
		public int? OriginDownvotes { get; set; }
		public int? OriginComments { get; set; }
		public int? OriginReposts { get; set; }
		public int Score { get; set; }
		public int Voted { get; set; }
		public bool HasReposted { get; set; }
		public int? OriginScore { get; set; }
		public int? OriginVoted { get; set; }


		public const int VOTE_UP = 1;
		public const int VOTE_DOWN = 0;
		public const int VOTE_NONE = -1;

		public string GetDatabaseID() => ID;

		[JsonConstructor]
		public Post(string iD, string publisherID, DateTime publishDate, DateTime editDate, int editTimes, string textContent, bool deleted, int imagesCount, string tags, PostVisibility visibility, PostVisibility reply, bool isRepost, string originPostID, int upvotes, int downvotes, int comments, int reposts, string publisherUsername, string publisherEmail, string publisherProfile, string originUserID, string originUserUsername, string originUserEmail, string originUserProfile, DateTime? originPublishDate, DateTime? originEditDate, int? originEditTimes, string originTextContent, bool? originDeleted, int? originImagesCount, string originTags, PostVisibility? originVisibility, PostVisibility? originReply, bool? originIsRepost, string originOriginPostID, int? originUpvotes, int? originDownvotes, int? originComments, int? originReposts, int score, int voted, bool hasReposted, int? originScore, int? originVoted) {
			ID = iD;
			PublisherID = publisherID;
			PublishDate = publishDate;
			EditDate = editDate;
			EditTimes = editTimes;
			TextContent = textContent;
			Deleted = deleted;
			ImagesCount = imagesCount;
			Tags = tags;
			Visibility = visibility;
			Reply = reply;
			IsRepost = isRepost;
			OriginPostID = originPostID;
			Upvotes = upvotes;
			Downvotes = downvotes;
			Comments = comments;
			Reposts = reposts;
			PublisherUsername = publisherUsername;
			PublisherEmail = publisherEmail;
			PublisherProfile = publisherProfile;
			OriginUserID = originUserID;
			OriginUserUsername = originUserUsername;
			OriginUserEmail = originUserEmail;
			OriginUserProfile = originUserProfile;
			OriginPublishDate = originPublishDate;
			OriginEditDate = originEditDate;
			OriginEditTimes = originEditTimes;
			OriginTextContent = originTextContent;
			OriginDeleted = originDeleted;
			OriginImagesCount = originImagesCount;
			OriginTags = originTags;
			OriginVisibility = originVisibility;
			OriginReply = originReply;
			OriginIsRepost = originIsRepost;
			OriginOriginPostID = originOriginPostID;
			OriginUpvotes = originUpvotes;
			OriginDownvotes = originDownvotes;
			OriginComments = originComments;
			OriginReposts = originReposts;
			Score = score;
			Voted = voted;
			HasReposted = hasReposted;
			OriginScore = originScore;
			OriginVoted = originVoted;
		}

		public Post(string iD, string publisherID, DateTime publishDate, DateTime editDate, int editTimes, string textContent, bool deleted, int imagesCount, string tags, PostVisibility visibility, PostVisibility reply, bool isRepost, string originPostID, int upvotes, int downvotes, int comments, int reposts, string publisherUsername, string publisherEmail, string publisherProfile, int score, int voted, bool hasReposted) {
			ID = iD;
			PublisherID = publisherID;
			PublishDate = publishDate;
			EditDate = editDate;
			EditTimes = editTimes;
			TextContent = textContent;
			Deleted = deleted;
			ImagesCount = imagesCount;
			Tags = tags;
			Visibility = visibility;
			Reply = reply;
			IsRepost = isRepost;
			OriginPostID = originPostID;
			Upvotes = upvotes;
			Downvotes = downvotes;
			Comments = comments;
			Reposts = reposts;
			PublisherUsername = publisherUsername;
			PublisherEmail = publisherEmail;
			PublisherProfile = publisherProfile;
			Score = score;
			Voted = voted;
			HasReposted = hasReposted;
		}

		public int ReadVoted() => IsRepost ? OriginVoted.Value : Voted;
		public int ReadImagesount() => IsRepost ? OriginImagesCount.Value : ImagesCount;

		public User GetPublisher() => new(PublisherID, PublisherUsername, PublisherEmail, PublisherProfile);

		public User GetOriginUser() {
			if (IsRepost) {
				return new User(OriginUserID, OriginUserUsername, OriginUserEmail, OriginUserProfile);
			} else {
				return null;
			}
		}

		public Post GetOriginPost() {
			if (IsRepost) {
				return new Post(
					iD: OriginPostID,
					publisherID: OriginUserID,
					publishDate: OriginEditDate.Value,
					editDate: OriginEditDate.Value,
					editTimes: OriginEditTimes.Value,
					textContent: OriginTextContent,
					deleted: OriginDeleted.Value,
					imagesCount: OriginImagesCount.Value,
					tags: OriginTags,
					visibility: OriginVisibility.Value,
					reply: OriginReply.Value,
					isRepost: OriginIsRepost.Value,
					originPostID: OriginOriginPostID,
					upvotes: OriginUpvotes.Value,
					downvotes: OriginDownvotes.Value,
					comments: OriginComments.Value,
					reposts: OriginReposts.Value,
					publisherUsername: OriginUserUsername,
					publisherEmail: OriginUserEmail,
					publisherProfile: OriginUserProfile,
					score: OriginScore.Value,
					voted: OriginVoted.Value,
					hasReposted: HasReposted
				);
			} else {
				return null;
			}
		}

		public string ReadID() => IsRepost ? OriginPostID : ID;

		public User ReadUser() => IsRepost ? GetOriginUser() : GetPublisher();

		public int ReadComments() => IsRepost ? OriginComments.Value : Comments;

		public int ReadReposts() => IsRepost ? OriginReposts.Value : Reposts;

		public int ReadUpvotes() => IsRepost ? OriginUpvotes.Value : Upvotes;

		public int ReadDownvotes() => IsRepost ? OriginDownvotes.Value : Downvotes;

		public string ReadTags() => IsRepost ? OriginTags : Tags;
	}
}
