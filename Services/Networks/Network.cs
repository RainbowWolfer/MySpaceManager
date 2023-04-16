using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;

namespace MySpaceManager.Services.Networks {
	public static class Network {
		public static async Task<string> GetRawAsync(string url) {
			using HttpClient client = new();
			using HttpResponseMessage message = await client.GetAsync(url);
			message.EnsureSuccessStatusCode();
			string content = await message.Content.ReadAsStringAsync();
			return content;
		}

		public static async Task<string> PostRawAsync(string url, string json) {
			using HttpClient client = new();

			StringContent data = new(json, Encoding.UTF8, "application/json");

			using HttpResponseMessage message = await client.PostAsync(url, data);
			message.EnsureSuccessStatusCode();
			string result = await message.Content.ReadAsStringAsync();
			return result;
		}

		public static async Task<T> GetAsync<T>(string url) {
			string json = await GetRawAsync(url);
			T t = JsonConvert.DeserializeObject<T>(json);
			return t;
		}
	}
}
