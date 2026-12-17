namespace BlackDeck.Data.V1192;

public sealed class DataModelFuseElement
{
	[JsonProperty("cards")]
	[Nullable(1)]
	public Dictionary<String, String> Slots; //Field offset: 0x10

	public DataModelFuseElement() { }

}

