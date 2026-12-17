namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class CollectionManifest
{
	[Nullable(0)]
	[ProtoContract]
	internal sealed class ManifestData
	{
		[CompilerGenerated]
		private readonly Dictionary<String, UInt64> <Table>k__BackingField; //Field offset: 0x10

		[JsonProperty]
		[ProtoMember(1)]
		public Dictionary<String, UInt64> Table
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ManifestData() { }

		[CompilerGenerated]
		public Dictionary<String, UInt64> get_Table() { }

	}

	public const string MANIFEST_ID = "Manifest"; //Field offset: 0x0
	private static readonly DataCollectionSerializer<ManifestData> ManifestSerializer; //Field offset: 0x0
	private Collection _collection; //Field offset: 0x10
	private ManifestData _data; //Field offset: 0x18

	public IDictionary<String, UInt64> Table
	{
		 get { } //Length: 28
	}

	public static Version THRESHHOLD_VERSION
	{
		 get { } //Length: 88
	}

	private static CollectionManifest() { }

	[NullableContext(2)]
	public CollectionManifest(Collection collection = null) { }

	public IDictionary<String, UInt64> get_Table() { }

	public static Version get_THRESHHOLD_VERSION() { }

	public Collection GetCollection() { }

}

