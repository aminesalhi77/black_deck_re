namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelDeck
{
	[CompilerGenerated]
	private string <DeckName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <LeaderID>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private List<String> <CardsIds>k__BackingField; //Field offset: 0x20

	[JsonProperty("CardsIds")]
	public List<String> CardsIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("DeckName")]
	public string DeckName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("LeaderID")]
	public string LeaderID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelDeck() { }

	public DataModelDeck(DataModelDeck other) { }

	public DataModelDeck(string deckName) { }

	public DataModelDeck(string deckName, string leaderId, List<String> cardsIDs) { }

	[CompilerGenerated]
	public List<String> get_CardsIds() { }

	[CompilerGenerated]
	public string get_DeckName() { }

	[CompilerGenerated]
	public string get_LeaderID() { }

	[CompilerGenerated]
	public void set_CardsIds(List<String> value) { }

	[CompilerGenerated]
	public void set_DeckName(string value) { }

	[CompilerGenerated]
	public void set_LeaderID(string value) { }

}

