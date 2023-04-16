using MySpaceManager.Models.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySpaceManager.Models {
	public class Comment : IDatabaseID<string> {
		public string ID { get; set; }
		public string UserID { get; set; }
		public string PostID { get; set; }
		public string TextContent { get; set; }
		public DateTime DateTime { get; set; }
		public string Username { get; set; }
		public string Email { get; set; }
		public string Profile { get; set; }
		public int Upvotes { get; set; }
		public int Downvotes { get; set; }
		public int Voted { get; set; }

		public int Score => Upvotes - Downvotes;


		[JsonConstructor]
		public Comment(string iD, string userID, string postID, string textContent, DateTime dateTime, string username, string email, string profile, int upvotes, int downvotes, int voted) {
			ID = iD;
			UserID = userID;
			PostID = postID;
			TextContent = textContent;
			DateTime = dateTime;
			Username = username;
			Email = email;
			Profile = profile;
			Upvotes = upvotes;
			Downvotes = downvotes;
			Voted = voted;
		}

		public string GetDatabaseID() => ID;
	}
}
