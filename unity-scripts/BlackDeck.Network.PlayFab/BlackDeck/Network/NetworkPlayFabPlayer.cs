using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using PlayFab.ClientModels;

namespace BlackDeck.Network;

[Serializable]
public sealed class NetworkPlayFabPlayer : NetworkPlayer
{
	public NetworkPlayFabPlayer([NotNull] LoginResult result)
	{
	}

	public NetworkPlayFabPlayer([NotNull] string id, [NotNull] PlayerProfileModel profile, [NotNull] UserAccountInfo account, Dictionary<string, string> titleData)
	{
	}
}
