using Newtonsoft.Json;

namespace MySpaceManager.Models {
	public enum PostVisibility {
		[JsonProperty("all")]
		All,
		[JsonProperty("follower")]
		Follower,
		[JsonProperty("none")]
		None
	}
}
