using Newtonsoft.Json;
using System;

namespace MySpaceManager.Models.Records {
	public class RepostRecord {
		[JsonProperty("post_id")]
		public string PostID { get; set; }

		[JsonProperty("user_id")]
		public string UserID { get; set; }

		[JsonProperty("username")]
		public string Username { get; set; }

		[JsonProperty("time")]
		public DateTime Time { get; set; }

		[JsonProperty("quote")]
		public string Quote { get; set; }

		[JsonConstructor]
		public RepostRecord(string postID, string userID, string username, DateTime time, string quote) {
			PostID = postID;
			UserID = userID;
			Username = username;
			Time = time;
			Quote = quote;
		}
	}
}
