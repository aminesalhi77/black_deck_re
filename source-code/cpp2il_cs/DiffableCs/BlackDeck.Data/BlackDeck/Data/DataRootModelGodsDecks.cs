namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelGodsDecks : DataRootModelBase, IDataModelGodsDecks
{
	[JsonProperty("Decks")]
	public Dictionary<String, DataModelDeck> Decks; //Field offset: 0x10

	[JsonIgnore]
	private override IReadOnlyDictionary<String, IDataModelDeck> BlackDeck.IDataModelGodsDecks.Decks
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Decks")]
	public Dictionary<String, DataModelDeck> DecksProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelGodsDecks() { }

	private override IReadOnlyDictionary<String, IDataModelDeck> BlackDeck.IDataModelGodsDecks.get_Decks() { }

	public void CopyDeck(string deckId, IDataModelDeck deck) { }

	public Dictionary<String, DataModelDeck> get_DecksProto() { }

	public override IDataModelDeck GetDeck(string deckName) { }

	public override bool HasDeck(string deckName) { }

	public void set_DecksProto(Dictionary<String, DataModelDeck> value) { }

}

