using MySpaceManager.Models.Interfaces;
using Newtonsoft.Json;

namespace MySpaceManager.Models {
	public class Manager : IDatabaseID<string> {
		public string ID { get; set; }
		public string Username { get; set; }
		public string Password { get; set; }

		public string GetDatabaseID() => ID;

		[JsonConstructor]
		public Manager(string iD, string username, string password) {
			ID = iD;
			Username = username;
			Password = password;
		}
	}
}
