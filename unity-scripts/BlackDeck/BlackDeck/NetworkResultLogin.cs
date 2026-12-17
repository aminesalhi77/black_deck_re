using System;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkResultLogin : INetworkResult
{
	[JsonProperty("context")]
	public NetworkContext Context { get; }

	[JsonProperty("is_banned")]
	public bool IsBanned { get; }

	[JsonProperty("is_created")]
	public bool IsCreated { get; }

	public bool IsOk => false;

	public NetworkResultLogin()
	{
	}

	public NetworkResultLogin(bool isBanned)
	{
	}

	public NetworkResultLogin([NotNull] NetworkContext context, bool isCreated)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
