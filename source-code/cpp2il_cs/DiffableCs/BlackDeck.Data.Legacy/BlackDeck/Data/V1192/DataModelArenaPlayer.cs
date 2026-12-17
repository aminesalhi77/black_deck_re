namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelArenaPlayer
{
	[JsonProperty("Id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("Name")]
	internal string Name; //Field offset: 0x18
	[JsonProperty("Avatar")]
	internal string Avatar; //Field offset: 0x20
	[JsonProperty("Rank")]
	internal int Rank; //Field offset: 0x28
	[JsonProperty("Position")]
	internal int Position; //Field offset: 0x2C
	[JsonProperty("Bot")]
	internal bool Bot; //Field offset: 0x30
	[JsonProperty("Cups")]
	public int Cups; //Field offset: 0x34
	[JsonProperty("League")]
	internal Leagues League; //Field offset: 0x38
	[JsonProperty("Faction")]
	internal Dictionary<FractionType, Int32> Faction; //Field offset: 0x40
	[JsonProperty("CardsAttack")]
	internal List<DataModelCard> CardsAttack; //Field offset: 0x48
	[JsonProperty("CardsDefend")]
	internal List<DataModelCard> CardsDefend; //Field offset: 0x50
	[JsonProperty("DeckPowerDefend")]
	public int DeckPowerDefend; //Field offset: 0x58
	[JsonProperty("IsDefendTime")]
	public bool IsDefendTime; //Field offset: 0x5C

	public DataModelArenaPlayer() { }

}

