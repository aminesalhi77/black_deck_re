namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelBaseDecks : DataRootModelBase, IDataModelDecks
{
	[JsonProperty("PlayerDecks")]
	public Dictionary<String, DataModelDeck> Decks; //Field offset: 0x10
	[JsonProperty("FrozenDecks")]
	public Dictionary<String, DataModelDeck> FrozenDecks; //Field offset: 0x18
	[JsonProperty("sd")]
	internal Dictionary<DeckType, ObscuredInt> selectedDecks; //Field offset: 0x20

	[JsonIgnore]
	private override IReadOnlyDictionary<String, IDataModelDeck> BlackDeck.IDataModelDecks.Decks
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, IDataModelDeck> BlackDeck.IDataModelDecks.FrozenDecks
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Decks")]
	public IDictionary<String, DataModelDeck> DecksProto
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	[JsonIgnore]
	public override string DefendDeck
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "FrozenDecks")]
	public IDictionary<String, DataModelDeck> FrozenDecksProto
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	[JsonIgnore]
	public override string SelectedDeck
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "selectedDecks")]
	public IDictionary<Int32, Int32> selectedDecksProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	public override string SelectedGuildBossDeck
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override string SelectedGuildWarAttackDeck
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override string SelectedGuildWarDefendDeck
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override string SelectedGuildWarGodsAttackDeck
	{
		 get { } //Length: 8
	}

	public DataRootModelBaseDecks(Dictionary<String, DataModelDeck> decks, int selectedDeckIndex, int defendDeckIndex) { }

	public DataRootModelBaseDecks(Dictionary<String, DataModelDeck> decks) { }

	[JsonConstructor]
	public DataRootModelBaseDecks() { }

	private override IReadOnlyDictionary<String, IDataModelDeck> BlackDeck.IDataModelDecks.get_Decks() { }

	private override IReadOnlyDictionary<String, IDataModelDeck> BlackDeck.IDataModelDecks.get_FrozenDecks() { }

	public void CopyDeck(string deckId, IDataModelDeck deck) { }

	public IDictionary<String, DataModelDeck> get_DecksProto() { }

	public override string get_DefendDeck() { }

	public IDictionary<String, DataModelDeck> get_FrozenDecksProto() { }

	public override string get_SelectedDeck() { }

	public IDictionary<Int32, Int32> get_selectedDecksProto() { }

	public override string get_SelectedGuildBossDeck() { }

	public override string get_SelectedGuildWarAttackDeck() { }

	public override string get_SelectedGuildWarDefendDeck() { }

	public override string get_SelectedGuildWarGodsAttackDeck() { }

	public override IDataModelDeck GetDeck(string deckName) { }

	public override IDataModelDeck GetFrozenDeck(string deckName) { }

	public override string GetSelectedDeck(DeckType deckType) { }

	public override int GetSelectedDeckIndex(DeckType deckType) { }

	public override bool HasDeck(string deckName) { }

	public void set_DecksProto(IDictionary<String, DataModelDeck> value) { }

	public void set_FrozenDecksProto(IDictionary<String, DataModelDeck> value) { }

	public void set_selectedDecksProto(IDictionary<Int32, Int32> value) { }

	public void SetupStartDecks(Dictionary<String, DataModelDeck> decks) { }

}

