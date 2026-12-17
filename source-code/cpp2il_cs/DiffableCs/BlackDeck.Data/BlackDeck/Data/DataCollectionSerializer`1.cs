namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DataCollectionSerializer : DataCollectionSerializer
{
	[CompilerGenerated]
	private string <CollectionId>k__BackingField; //Field offset: 0x0

	[PublicAPI]
	public private string CollectionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DataCollectionSerializer`1(string collectionId, bool isSupportBinary) { }

	public virtual object FromBinary(Byte[] bytes) { }

	public virtual object FromJson(string json, bool useConverters) { }

	[CompilerGenerated]
	public string get_CollectionId() { }

	[CompilerGenerated]
	private void set_CollectionId(string value) { }

	public virtual Byte[] ToBinary(object target) { }

	public virtual string ToJson(object target, bool useConverters) { }

	public virtual string ToJsonGzip(object target, bool useConverters) { }

}

