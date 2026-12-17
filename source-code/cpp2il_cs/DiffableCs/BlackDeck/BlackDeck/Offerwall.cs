namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class Offerwall
{
	[JsonProperty("id")]
	public string Id; //Field offset: 0x10
	[JsonProperty("external_id")]
	public string ExternalId; //Field offset: 0x18
	[JsonProperty("create_time")]
	public DateTime CreateTime; //Field offset: 0x20
	[JsonProperty("user_id")]
	public string UserId; //Field offset: 0x28
	[JsonProperty("currency")]
	public long Currency; //Field offset: 0x30
	[JsonProperty("looted")]
	public bool Looted; //Field offset: 0x38

	public Offerwall() { }

}

