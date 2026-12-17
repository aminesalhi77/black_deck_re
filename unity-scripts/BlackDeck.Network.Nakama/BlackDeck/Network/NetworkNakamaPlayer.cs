using System;
using JetBrains.Annotations;
using Nakama;
using Newtonsoft.Json.Linq;

namespace BlackDeck.Network;

[Serializable]
public sealed class NetworkNakamaPlayer : NetworkPlayer
{
	public NetworkNakamaPlayer([NotNull] IApiAccount account, JObject? pfLink)
	{
	}
}
