using System;
using BlackDeck.Network;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public abstract class NetworkContext : INetworkContext
{
	[JsonProperty("mode")]
	public abstract NetworkMode Mode { get; }

	[JsonProperty("type")]
	public ConfigEnums.LoginProviderType Type { get; }

	[JsonProperty("token")]
	public string Token { get; }

	[JsonProperty("player")]
	public NetworkPlayer Player { get; private set; }

	[JsonIgnore]
	public LoadBalancerSession? LoadBalancerSession { get; }

	protected NetworkContext(ConfigEnums.LoginProviderType type, string token, LoadBalancerSession? loadBalancerSession, [NotNull] NetworkPlayer player)
	{
	}

	public void OnUpdatePlayer([NotNull] NetworkPlayer player)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public virtual void TrackTime()
	{
	}

	public virtual void OnSessionExpired()
	{
	}
}
