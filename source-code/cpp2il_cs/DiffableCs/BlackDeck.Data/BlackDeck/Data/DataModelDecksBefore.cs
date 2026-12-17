namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelDecksBefore : DataModelBase
{
	[JsonProperty("PlayerDecks")]
	public Dictionary<String, DataModelDeck> Decks; //Field offset: 0x10
	[JsonProperty("FrozenDecks")]
	public Dictionary<String, DataModelDeck> FrozenDecks; //Field offset: 0x18
	[JsonProperty("sd")]
	internal Dictionary<DeckType, ObscuredInt> selectedDecks; //Field offset: 0x20

	[JsonIgnore]
	[ProtoMember(2, Name = "Decks")]
	public IDictionary<String, DataModelDeck> DecksProto
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "FrozenDecks")]
	public IDictionary<String, DataModelDeck> FrozenDecksProto
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "selectedDecks")]
	public IDictionary<Int32, Int32> selectedDecksProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonConstructor]
	public DataModelDecksBefore() { }

	public IDictionary<String, DataModelDeck> get_DecksProto() { }

	public IDictionary<String, DataModelDeck> get_FrozenDecksProto() { }

	public IDictionary<Int32, Int32> get_selectedDecksProto() { }

	public void set_DecksProto(IDictionary<String, DataModelDeck> value) { }

	public void set_FrozenDecksProto(IDictionary<String, DataModelDeck> value) { }

	public void set_selectedDecksProto(IDictionary<Int32, Int32> value) { }

}

