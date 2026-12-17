namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataRootModelInfo
{
	[JsonProperty("PlayerID")]
	public string PlayerID; //Field offset: 0x10
	[JsonProperty("PlayerName")]
	public string PlayerName; //Field offset: 0x18
	[JsonProperty("IsNameChanged")]
	public bool IsNameChanged; //Field offset: 0x20
	[JsonProperty("AvatarIndex")]
	public int AvatarIndex; //Field offset: 0x24
	[JsonProperty("Decks")]
	public DataModelDecks Decks; //Field offset: 0x28
	[JsonProperty("Stages")]
	public Dictionary<String, Boolean> Stages; //Field offset: 0x30
	[JsonProperty("FavoritesCards")]
	public List<String> FavoritesCards; //Field offset: 0x38
	[JsonProperty("NeedShowWindow")]
	public Dictionary<LockFeature, Boolean> NeedShowWindow; //Field offset: 0x40

	public DataRootModelInfo() { }

}

