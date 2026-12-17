namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelIndexSummon : DataModelBase
{
	[JsonProperty("SummonType")]
	internal string summonType; //Field offset: 0x10
	[JsonProperty("Indexes", ObjectCreationHandling = ObjectCreationHandling::Replace (2))]
	internal List<ObscuredInt> indexes; //Field offset: 0x18

	[JsonIgnore]
	[ProtoMember(2, Name = "indexes", OverwriteList = True)]
	public IList<Int32> indexesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "summonType")]
	public string summonTypeProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelIndexSummon() { }

	internal DataModelIndexSummon(string newSummonType, ObscuredInt[] newIndexes) { }

	public IList<Int32> get_indexesProto() { }

	public string get_summonTypeProto() { }

	internal int GetSummonIndex(SummonRarityType rarity) { }

	public void set_indexesProto(IList<Int32> value) { }

	public void set_summonTypeProto(string value) { }

	internal void SetSummonIndex(SummonRarityType rarity, int value) { }

}

