using MySpaceManager.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;

namespace MySpaceManager.Services.Locals {
	public static class Local {
		private const string SETTINGS_NAME = "Settings.json";
		public static StorageFolder LocalFolder => ApplicationData.Current.LocalFolder;
		public static StorageFile SettingsFile { get; private set; }

		static Local() {	
			Debug.WriteLine(LocalFolder.Path);
		}

		public static async Task<LocalSettings> Initialize() {
			SettingsFile = await LocalFolder.CreateFileAsync(SETTINGS_NAME, CreationCollisionOption.OpenIfExists);
			string json = await FileIO.ReadTextAsync(SettingsFile);
			return JsonConvert.DeserializeObject<LocalSettings>(json) ?? new LocalSettings();
		}

		public static async Task SaveSettings(LocalSettings local) {
			string json = JsonConvert.SerializeObject(local);
			await FileIO.WriteTextAsync(SettingsFile, json);
		}
	}
}
