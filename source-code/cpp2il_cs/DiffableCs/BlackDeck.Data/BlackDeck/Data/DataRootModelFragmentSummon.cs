namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelFragmentSummon : DataRootModelBase, IDataModelFragmentSummon
{
	[JsonProperty("Shards")]
	public Dictionary<String, ObscuredInt> shards; //Field offset: 0x10
	[JsonProperty("Limit")]
	public Dictionary<String, ObscuredInt> limit; //Field offset: 0x18

	[JsonIgnore]
	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelFragmentSummon.Limit
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelFragmentSummon.Shards
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "limit")]
	public IDictionary<String, Int32> limitProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "shards")]
	public IDictionary<String, Int32> shardsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	public DataRootModelFragmentSummon() { }

	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelFragmentSummon.get_Limit() { }

	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelFragmentSummon.get_Shards() { }

	public IDictionary<String, Int32> get_limitProto() { }

	public IDictionary<String, Int32> get_shardsProto() { }

	public void set_limitProto(IDictionary<String, Int32> value) { }

	public void set_shardsProto(IDictionary<String, Int32> value) { }

}

