using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelOffersCooldown
{
	[JsonProperty("unlocks")]
	public long unlocks { get; private set; }

	[JsonConstructor]
	public DataModelOffersCooldown()
	{
	}

	public DataModelOffersCooldown(long rawTicks)
	{
	}
}
