using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class Offerwall
{
	[JsonProperty("id")]
	public string Id;

	[JsonProperty("external_id")]
	public string ExternalId;

	[JsonProperty("create_time")]
	public DateTime CreateTime;

	[JsonProperty("user_id")]
	public string UserId;

	[JsonProperty("currency")]
	public long Currency;

	[JsonProperty("looted")]
	public bool Looted;
}
