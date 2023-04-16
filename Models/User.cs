using MySpaceManager.Models.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace MySpaceManager.Models {
	public class User : IDatabaseID<string>, IEquatable<User> {
		public string ID { get; set; }
		public string Username { get; set; }
		public string Password { get; set; }
		public string Email { get; set; }
		public string ProfileDescription { get; set; }
		public int? Banned { get; set; }

		public bool IsBanned => Banned != null;

		public string GetDatabaseID() => ID;

		public override bool Equals(object obj) {
			return Equals(obj as User);
		}

		public bool Equals(User other) {
			return other is not null &&
				   ID == other.ID;
		}

		public override int GetHashCode() {
			int hashCode = 334449218;
			hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ID);
			hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Username);
			hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Password);
			hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Email);
			hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ProfileDescription);
			hashCode = hashCode * -1521134295 + Banned.GetHashCode();
			hashCode = hashCode * -1521134295 + IsBanned.GetHashCode();
			return hashCode;
		}

		[JsonConstructor]
		public User(string iD, string username, string password, string email, string profileDescription, int? banned) {
			ID = iD;
			Username = username;
			Password = password;
			Email = email;
			ProfileDescription = profileDescription;
			Banned = banned;
		}

		public User(string iD, string username, string email, string profileDescription) {
			ID = iD;
			Username = username;
			Password = "";
			Email = email;
			ProfileDescription = profileDescription;
		}

		public static bool operator ==(User left, User right) {
			return EqualityComparer<User>.Default.Equals(left, right);
		}

		public static bool operator !=(User left, User right) {
			return !(left == right);
		}
	}
}
