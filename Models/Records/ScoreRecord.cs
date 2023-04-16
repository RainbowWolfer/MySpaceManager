using Newtonsoft.Json;
using System;

namespace MySpaceManager.Models.Records {
	public class ScoreRecord {
		[JsonProperty("like_id")]
		public string LikeID { get; set; }

		[JsonProperty("user_id")]
		public string UserID { get; set; }

		[JsonProperty("username")]
		public string Username { get; set; }

		[JsonProperty("time")]
		public DateTime Time { get; set; }

		[JsonProperty("vote")]
		public int Vote { get; set; }

		[JsonConstructor]
		public ScoreRecord(string likeID, string userID, string username, DateTime time, int vote) {
			LikeID = likeID;
			UserID = userID;
			Username = username;
			Time = time;
			Vote = vote;
		}
	}
}
