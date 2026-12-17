namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelDecks
{
	[CompilerGenerated]
	private Dictionary<String, DataModelDeck> <Decks>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <DefendDeck>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <SelectedDeck>k__BackingField; //Field offset: 0x20

	[JsonProperty("PlayerDecks")]
	public Dictionary<String, DataModelDeck> Decks
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("DefendDeck")]
	public string DefendDeck
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("SelectedDeck")]
	public string SelectedDeck
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelDecks() { }

	public DataModelDecks(Dictionary<String, DataModelDeck> decks) { }

	public DataModelDecks(string defendDeck, string selectedDeck, Dictionary<String, DataModelDeck> decks) { }

	[CompilerGenerated]
	public Dictionary<String, DataModelDeck> get_Decks() { }

	[CompilerGenerated]
	public string get_DefendDeck() { }

	[CompilerGenerated]
	public string get_SelectedDeck() { }

	[CompilerGenerated]
	public void set_Decks(Dictionary<String, DataModelDeck> value) { }

	[CompilerGenerated]
	public void set_DefendDeck(string value) { }

	[CompilerGenerated]
	public void set_SelectedDeck(string value) { }

}

