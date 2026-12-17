namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelCards : DataRootModelBase
{
	[JsonProperty("Cards")]
	public List<DataModelCard> Cards; //Field offset: 0x10
	[JsonProperty("FoundCards")]
	public List<ObscuredString> FoundCards; //Field offset: 0x18
	[JsonProperty("NewFoundCards")]
	public List<ObscuredString> NewFoundCards; //Field offset: 0x20
	[JsonProperty("ClaimRewardCards")]
	public List<ObscuredString> ClaimRewardCards; //Field offset: 0x28
	[JsonProperty("SummonIndices")]
	public List<DataModelIndexSummon> SummonIndices; //Field offset: 0x30

	[JsonIgnore]
	[ProtoMember(1, Name = "Cards")]
	public List<DataModelCard> CardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "ClaimRewardCards")]
	public IList<String> ClaimRewardCardsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "FoundCards")]
	public IList<String> FoundCardsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "NewFoundCards")]
	public IList<String> NewFoundCardsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "SummonIndices")]
	public List<DataModelIndexSummon> SummonIndicesProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataRootModelCards() { }

	internal DataRootModelCards(List<DataModelCard> cards) { }

	internal DataRootModelCards(List<DataModelCard> cards, List<DataModelIndexSummon> indexes) { }

	public List<DataModelCard> get_CardsProto() { }

	public IList<String> get_ClaimRewardCardsProto() { }

	public IList<String> get_FoundCardsProto() { }

	public IList<String> get_NewFoundCardsProto() { }

	public List<DataModelIndexSummon> get_SummonIndicesProto() { }

	public void set_CardsProto(List<DataModelCard> value) { }

	public void set_ClaimRewardCardsProto(IList<String> value) { }

	public void set_FoundCardsProto(IList<String> value) { }

	public void set_NewFoundCardsProto(IList<String> value) { }

	public void set_SummonIndicesProto(List<DataModelIndexSummon> value) { }

}

