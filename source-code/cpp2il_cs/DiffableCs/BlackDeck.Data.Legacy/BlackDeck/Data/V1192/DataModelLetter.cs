namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelLetter
{
	[JsonProperty("i")]
	public string id; //Field offset: 0x10
	[JsonProperty("t")]
	public LetterType type; //Field offset: 0x18
	[JsonProperty("s")]
	public DateTime startTime; //Field offset: 0x20
	[JsonProperty("e")]
	public float duration; //Field offset: 0x28
	[JsonProperty("l")]
	public List<DataModelItem> lootOverflow; //Field offset: 0x30
	[JsonProperty("st")]
	public LetterState state; //Field offset: 0x38
	[JsonProperty("n")]
	public bool isNew; //Field offset: 0x3C

	[JsonConstructor]
	public DataModelLetter() { }

	public DataModelLetter(string id, LetterType type, LetterState state, DateTime startTime, float duration) { }

	public DataModelLetter(DataModelLetter sourceLetter, LetterState state, DateTime startTime, List<DataModelItem> loot) { }

}

