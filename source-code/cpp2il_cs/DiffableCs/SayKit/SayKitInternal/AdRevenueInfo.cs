namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class AdRevenueInfo
{
	[JsonProperty("ID")]
	public string ID; //Field offset: 0x10
	[JsonProperty("SubID")]
	public string SubID; //Field offset: 0x18
	[JsonConverter(typeof(SayKitDoubleConverter))]
	[JsonProperty("Amount")]
	public double Amount; //Field offset: 0x20

	[JsonConstructor]
	[Preserve]
	public AdRevenueInfo() { }

}

