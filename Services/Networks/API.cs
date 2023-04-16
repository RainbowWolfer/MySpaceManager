using MySpaceManager.Models;
using MySpaceManager.Models.NetPostModels;
using MySpaceManager.Models.Records;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySpaceManager.Services.Networks {
	public static class API {
		public const string ADDRESS = "43.139.126.11";
		public const int PORT = 4500;

		public static readonly string BASE = $"http://{ADDRESS}:{PORT}";


		public static string GetUserAvatarURL(string id) {
			return $"{BASE}/user/avatar?id={id}";
		}

		public static async Task<Manager> Login(string username, string password) {
			return await Network.GetAsync<Manager>($"{BASE}/manager/login?username={username}&password={password}");
		}

		public static async Task<User> GetUserByID(string id) {
			return await Network.GetAsync<User>($"{BASE}/manager/user?id={id}");
		}

		public static async Task<User[]> SearchUsersByName(string text) {
			return await Network.GetAsync<User[]>($"{BASE}/manager/search?username={text}") ?? Array.Empty<User>();
		}

		public static async Task<User[]> GetFollowersByUserID(string userID) {
			return await Network.GetAsync<User[]>($"{BASE}/user/getFollowers?user_id={userID}") ?? Array.Empty<User>();
		}

		public static async Task<Post[]> GetPostsByUserID(string userID) {
			return await Network.GetAsync<Post[]>($"{BASE}/post/user?email=.&password=.&target_id={userID}&offset=0&limit=5") ?? Array.Empty<Post>();
		}

		public static async Task<Post[]> GetPosts() {
			return await Network.GetAsync<Post[]>($"{BASE}/post?posts_type=all&offset=0") ?? Array.Empty<Post>();
		}

		public static async Task<RepostRecord[]> GetRepostRecords(string postID) {
			return await Network.GetAsync<RepostRecord[]>($"{BASE}/post/repostRecords?post_id={postID}&offset=0") ?? Array.Empty<RepostRecord>();
		}

		public static async Task<ScoreRecord[]> GetScoreRecords(string postID) {
			return await Network.GetAsync<ScoreRecord[]>($"{BASE}/post/scoreRecords?post_id={postID}&offset=0") ?? Array.Empty<ScoreRecord>();
		}

		public static async Task<Comment[]> GetCommentsByPostID(string postID) {
			return await Network.GetAsync<Comment[]>($"{BASE}/post/comments?post_id={postID}&offset=0") ?? Array.Empty<Comment>();
		}

		public static async Task DeletePost(string postID) {
			string json = JsonConvert.SerializeObject(new DeletePostModel(postID));
			await Network.PostRawAsync($"{BASE}/manager/post/delete", json);
		}

		public static async Task BanUser(string userID, bool isBanned) {
			string json = JsonConvert.SerializeObject(new BanUserModel(userID, isBanned));
			await Network.PostRawAsync($"{BASE}/manager/user/ban", json);
		}
	}
}
