using Newtonsoft.Json;

namespace MySpaceManager.Models.NetPostModels {
	public class DeletePostModel {
		[JsonProperty("post_id")]
		public string PostID { get; set; }

		[JsonConstructor]
		public DeletePostModel(string postID) {
			PostID = postID;
		}
	}
}
