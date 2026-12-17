namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class AssetBundlesConfigLegacy : IAssetBundles
{
	[Nullable(0)]
	internal class Bundle : IBundle
	{
		[JsonProperty("name")]
		private string _name; //Field offset: 0x10
		[JsonProperty("size")]
		private int _size; //Field offset: 0x18
		[JsonProperty("hash")]
		private string _hash; //Field offset: 0x20
		[JsonProperty("abTest")]
		private int _abGroup; //Field offset: 0x28

		[JsonIgnore]
		public override int AbGroup
		{
			 get { } //Length: 8
		}

		[JsonIgnore]
		public override string Hash
		{
			 get { } //Length: 8
		}

		[JsonIgnore]
		public override string Name
		{
			 get { } //Length: 8
		}

		[JsonIgnore]
		public override int Size
		{
			 get { } //Length: 8
		}

		public Bundle(string name, int size, string hash, int abGroup) { }

		public Bundle() { }

		public override int get_AbGroup() { }

		public override string get_Hash() { }

		public override string get_Name() { }

		public override int get_Size() { }

	}

	[Nullable(0)]
	internal class Bundles : IBundles
	{
		[JsonProperty("id")]
		private string _id; //Field offset: 0x10
		[JsonProperty("bundle")]
		private List<Bundle> _bundle; //Field offset: 0x18
		[JsonProperty("removeBundle")]
		private List<String> _removeBundle; //Field offset: 0x20

		[JsonIgnore]
		public override IReadOnlyList<IBundle> Bundle
		{
			 get { } //Length: 8
		}

		[JsonIgnore]
		public override string Id
		{
			 get { } //Length: 8
		}

		[JsonIgnore]
		public override IReadOnlyList<String> RemoveBundle
		{
			 get { } //Length: 8
		}

		public Bundles(string id, List<Bundle> bundle, List<String> removeBundle) { }

		public override IReadOnlyList<IBundle> get_Bundle() { }

		public override string get_Id() { }

		public override IReadOnlyList<String> get_RemoveBundle() { }

	}

	[Nullable(0)]
	internal class BundlesLinks
	{
		[JsonProperty("version")]
		public string version; //Field offset: 0x10
		[JsonProperty("link")]
		public string link; //Field offset: 0x18

		public BundlesLinks() { }

	}

	[JsonProperty("versionConfigs")]
	[SerializeField]
	private List<VersionConfig> versionConfigs; //Field offset: 0x10
	[JsonProperty("androidBundles")]
	[SerializeField]
	private List<Bundles> androidBundles; //Field offset: 0x18
	[JsonProperty("iosBundles")]
	[SerializeField]
	private List<Bundles> iosBundles; //Field offset: 0x20
	[JsonProperty("actualVersions")]
	[SerializeField]
	private List<String> actualVersions; //Field offset: 0x28
	[JsonProperty("links")]
	public List<BundlesLinks> links; //Field offset: 0x30

	[JsonIgnore]
	public IReadOnlyList<IBundles> AndroidBundles
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public IReadOnlyList<IBundles> IOSBundles
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public IReadOnlyList<IVersionConfig> VersionConfigs
	{
		 get { } //Length: 8
	}

	public AssetBundlesConfigLegacy() { }

	public IReadOnlyList<IBundles> get_AndroidBundles() { }

	public IReadOnlyList<IBundles> get_IOSBundles() { }

	public IReadOnlyList<IVersionConfig> get_VersionConfigs() { }

	public IBundles GetBundlesByID(string id, RuntimePlatform platform) { }

}

