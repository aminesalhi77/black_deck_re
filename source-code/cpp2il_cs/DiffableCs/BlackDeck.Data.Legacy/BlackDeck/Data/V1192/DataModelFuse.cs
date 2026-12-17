namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public class DataModelFuse
{
	[JsonProperty("ShowedAlerts")]
	public List<String> idShowedAlerts; //Field offset: 0x10
	[JsonProperty("FuseLimit")]
	public Dictionary<String, Int32> FuseLimit; //Field offset: 0x18
	[JsonProperty("Fuses")]
	public Dictionary<String, DataModelFuseElement> Fuses; //Field offset: 0x20

	public DataModelFuse() { }

}

