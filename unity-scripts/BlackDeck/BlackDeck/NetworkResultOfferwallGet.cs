using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkResultOfferwallGet : NetworkBackendResult
{
	[JsonProperty("offer_walls")]
	public List<Offerwall> Offerwalls;
}
