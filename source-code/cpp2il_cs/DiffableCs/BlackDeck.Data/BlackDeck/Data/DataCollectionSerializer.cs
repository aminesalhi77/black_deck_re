namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public abstract class DataCollectionSerializer
{
	protected static readonly MemoryStream CachedStream; //Field offset: 0x0
	protected static readonly StreamWriter StreamWriter; //Field offset: 0x8
	protected static readonly JsonTextWriter JsonTextWriter; //Field offset: 0x10
	protected static readonly JsonSerializer JsonSerializer; //Field offset: 0x18
	protected static readonly JsonSerializer JsonSerializerNoConveters; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsSupportBinary>k__BackingField; //Field offset: 0x10

	[PublicAPI]
	public private bool IsSupportBinary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	private static DataCollectionSerializer() { }

	protected DataCollectionSerializer(bool isSupportBinary) { }

	public abstract object FromBinary(Byte[] bytes) { }

	public abstract object FromJson(string json, bool useConverters) { }

	[CompilerGenerated]
	public bool get_IsSupportBinary() { }

	[CompilerGenerated]
	private void set_IsSupportBinary(bool value) { }

	public abstract Byte[] ToBinary(object target) { }

	public abstract string ToJson(object target, bool useConverters) { }

	public abstract string ToJsonGzip(object target, bool useConverters) { }

}

