namespace BlackDeck.Config;

internal class ItemMap
{
	[FromCsv("Item")]
	[JsonProperty("Item")]
	[Nullable(1)]
	[SerializeField]
	private string Item; //Field offset: 0x10
	[FromCsv("Quantity")]
	[JsonProperty("Quantity")]
	[SerializeField]
	private int Quantity; //Field offset: 0x18
	[FromCsv("day_1")]
	[JsonProperty("day_1")]
	[SerializeField]
	private int day_1; //Field offset: 0x1C
	[FromCsv("day_2")]
	[JsonProperty("day_2")]
	[SerializeField]
	private int day_2; //Field offset: 0x20
	[FromCsv("day_3")]
	[JsonProperty("day_3")]
	[SerializeField]
	private int day_3; //Field offset: 0x24
	[FromCsv("day_4")]
	[JsonProperty("day_4")]
	[SerializeField]
	private int day_4; //Field offset: 0x28
	[FromCsv("day_5")]
	[JsonProperty("day_5")]
	[SerializeField]
	private int day_5; //Field offset: 0x2C
	[FromCsv("day_6")]
	[JsonProperty("day_6")]
	[SerializeField]
	private int day_6; //Field offset: 0x30
	[FromCsv("day_7")]
	[JsonProperty("day_7")]
	[SerializeField]
	private int day_7; //Field offset: 0x34
	[FromCsv("day_14")]
	[JsonProperty("day_14")]
	[SerializeField]
	private int day_14; //Field offset: 0x38
	[FromCsv("day_30")]
	[JsonProperty("day_30")]
	[SerializeField]
	private int day_30; //Field offset: 0x3C
	[FromCsv("all_time")]
	[JsonProperty("all_time")]
	[SerializeField]
	private int allTime; //Field offset: 0x40

	public ItemMap() { }

}

