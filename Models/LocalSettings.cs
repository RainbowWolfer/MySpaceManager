using MySpaceManager.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySpaceManager.Models {
	public class LocalSettings {
		public string Username { get; set; }
		public string Password { get; set; }

		public string Language { get; set; }

		public LocalSettings() {
			
		}

		[JsonConstructor]
		public LocalSettings(string username, string password, string language) {
			Username = username;
			Password = password;
			Language = language;
		}

		public bool HasUser() => Username.IsNotBlank() && Password.IsNotBlank();
	}
}
