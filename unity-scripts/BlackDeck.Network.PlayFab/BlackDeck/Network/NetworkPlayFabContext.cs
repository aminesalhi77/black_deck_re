using System;
using JetBrains.Annotations;
using Newtonsoft.Json;
using PlayFab;
using PlayFab.ClientModels;

namespace BlackDeck.Network;

[Serializable]
public sealed class NetworkPlayFabContext : NetworkContext
{
	[JsonIgnore]
	public PlayFabAuthenticationContext PlayFabContext { get; private set; }

	public override NetworkMode Mode => NetworkMode.Unknown;

	public NetworkPlayFabContext(ConfigEnums.LoginProviderType type, string token, [NotNull] LoginResult loginResult)
		: base(ConfigEnums.LoginProviderType.None, null, null, null)
	{
	}
}
