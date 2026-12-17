namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class AdInfo
{
	[JsonProperty("adunit")]
	public string MaxAdUnit; //Field offset: 0x10
	[JsonProperty("network_name")]
	public string NetworkName; //Field offset: 0x18
	[JsonProperty("creative_id")]
	public string MaxCreativeId; //Field offset: 0x20
	[JsonConverter(typeof(SayKitDoubleConverter))]
	[JsonProperty("cpm")]
	public double Cpm; //Field offset: 0x28

	[JsonConstructor]
	[Preserve]
	public AdInfo() { }

}

