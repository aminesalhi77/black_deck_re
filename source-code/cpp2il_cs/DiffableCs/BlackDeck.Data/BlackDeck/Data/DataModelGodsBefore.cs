namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelGodsBefore : DataModelBase
{
	[JsonProperty("Cards")]
	public List<DataModelCard> Cards; //Field offset: 0x10
	[JsonProperty("Shards")]
	public Dictionary<String, Int32> Shards; //Field offset: 0x18
	[JsonProperty("Decks")]
	public Dictionary<String, DataModelDeck> Decks; //Field offset: 0x20
	[JsonProperty("AltarsMultipliers")]
	public Single[] AltarsMultipliers; //Field offset: 0x28
	[JsonProperty("NewFoundedCards")]
	public Dictionary<String, Boolean> NewFoundedCards; //Field offset: 0x30

	[JsonIgnore]
	[ProtoMember(5, Name = "AltarsMultipliers")]
	public Single[] AltarsMultipliersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Cards")]
	public List<DataModelCard> CardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "Decks")]
	public Dictionary<String, DataModelDeck> DecksProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "NewFoundedCards")]
	public Dictionary<String, Boolean> NewFoundedCardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Shards")]
	public Dictionary<String, Int32> ShardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataModelGodsBefore() { }

	public Single[] get_AltarsMultipliersProto() { }

	public List<DataModelCard> get_CardsProto() { }

	public Dictionary<String, DataModelDeck> get_DecksProto() { }

	public Dictionary<String, Boolean> get_NewFoundedCardsProto() { }

	public Dictionary<String, Int32> get_ShardsProto() { }

	public void set_AltarsMultipliersProto(Single[] value) { }

	public void set_CardsProto(List<DataModelCard> value) { }

	public void set_DecksProto(Dictionary<String, DataModelDeck> value) { }

	public void set_NewFoundedCardsProto(Dictionary<String, Boolean> value) { }

	public void set_ShardsProto(Dictionary<String, Int32> value) { }

}

