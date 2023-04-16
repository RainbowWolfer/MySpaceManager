using MySpaceManager.Models;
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

		public static async Task<User[]> SearchUsersByName(string text) {
			return await Network.GetAsync<User[]>($"{BASE}/manager/search?username={text}") ?? Array.Empty<User>();
		}

		public static async Task<User[]> GetFollowersByUserID(string userID) {
			return await Network.GetAsync<User[]>($"{BASE}/user/getFollowers?user_id={userID}") ?? Array.Empty<User>();
		}

		public static async Task<Post[]> GetPostsByUserID(string userID) {
			return await Network.GetAsync<Post[]>($"{BASE}/post/user?email=.&password=.&target_id={userID}&offset=0&limit=5");
		}

		public static async Task<Post[]> GetPosts() {
			return await Network.GetAsync<Post[]>($"{BASE}/post?posts_type=all&offset=0");
		}
	}
}
