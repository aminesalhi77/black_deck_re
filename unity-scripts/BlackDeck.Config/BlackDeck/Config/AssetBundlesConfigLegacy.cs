using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class AssetBundlesConfigLegacy : IAssetBundles
{
	[Serializable]
	public class BundlesLinks
	{
		[JsonProperty("version")]
		public string version;

		[JsonProperty("link")]
		public string link;
	}

	[Serializable]
	public class Bundles : IBundles
	{
		[JsonProperty("id")]
		private string _id;

		[JsonProperty("bundle")]
		private List<Bundle> _bundle;

		[JsonProperty("removeBundle")]
		private List<string> _removeBundle;

		[JsonIgnore]
		public string Id => null;

		[JsonIgnore]
		public IReadOnlyList<IBundle> Bundle => null;

		[JsonIgnore]
		public IReadOnlyList<string> RemoveBundle => null;

		public Bundles(string id, List<Bundle> bundle, List<string> removeBundle)
		{
		}
	}

	[Serializable]
	public class Bundle : IBundle
	{
		[JsonProperty("name")]
		private string _name;

		[JsonProperty("size")]
		private int _size;

		[JsonProperty("hash")]
		private string _hash;

		[JsonProperty("abTest")]
		private int _abGroup;

		[JsonIgnore]
		public string Name => null;

		[JsonIgnore]
		public int Size => 0;

		[JsonIgnore]
		public string Hash => null;

		[JsonIgnore]
		public int AbGroup => 0;

		public Bundle(string name, int size, string hash, int abGroup)
		{
		}

		public Bundle()
		{
		}
	}

	[JsonProperty("versionConfigs")]
	[SerializeField]
	private List<VersionConfig> versionConfigs;

	[SerializeField]
	[JsonProperty("androidBundles")]
	private List<Bundles> androidBundles;

	[SerializeField]
	[JsonProperty("iosBundles")]
	private List<Bundles> iosBundles;

	[SerializeField]
	[JsonProperty("actualVersions")]
	private List<string> actualVersions;

	[JsonProperty("links")]
	public List<BundlesLinks> links;

	[JsonIgnore]
	public IReadOnlyList<IVersionConfig> VersionConfigs => null;

	[JsonIgnore]
	public IReadOnlyList<IBundles> AndroidBundles => null;

	[JsonIgnore]
	public IReadOnlyList<IBundles> IOSBundles => null;

	public IBundles GetBundlesByID(string id, RuntimePlatform platform)
	{
		return null;
	}
}
