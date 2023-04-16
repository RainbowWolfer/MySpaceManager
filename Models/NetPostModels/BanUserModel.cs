namespace MySpaceManager.Models.NetPostModels {
	public class BanUserModel {
		public string UserID { get; set; }
		public bool IsBanned { get; set; }

		public BanUserModel(string userID, bool isBanned) {
			UserID = userID;
			IsBanned = isBanned;
		}
	}
}
