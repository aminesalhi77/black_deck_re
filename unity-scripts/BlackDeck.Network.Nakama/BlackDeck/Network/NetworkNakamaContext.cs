using System;
using JetBrains.Annotations;
using Nakama;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlackDeck.Network;

[Serializable]
public sealed class NetworkNakamaContext : NetworkContext, IDisposable
{
	private NakamaRealtimeSubsystem _realtimeSubsystem;

	private bool _isExpired;

	private bool _isExpiredRefresh;

	[JsonIgnore]
	public IClient Client { get; private set; }

	[JsonIgnore]
	public INetworkRealtimeSubsystem RealtimeSubsystem => null;

	[JsonIgnore]
	private NetworkNakamaTimeTracker TimeTracker { get; set; }

	[JsonIgnore]
	public ISession Session { get; private set; }

	[JsonIgnore]
	public override NetworkMode Mode => NetworkMode.Unknown;

	[JsonIgnore]
	public string? MailCursor { get; set; }

	public void OnUpdateSession(ISession session)
	{
	}

	public override void OnSessionExpired()
	{
	}

	[Pure]
	[PublicAPI]
	public bool IsExpired(DateTime serverTime)
	{
		return false;
	}

	[Pure]
	[PublicAPI]
	public bool IsExpiredRefresh(DateTime serverTime)
	{
		return false;
	}

	public NetworkNakamaContext(ConfigEnums.LoginProviderType type, string token, NetworkNakamaTimeTracker timeTracker, [NotNull] IClient client, [NotNull] ISession session, [NotNull] IApiAccount account, JObject pfLink, LoadBalancerSession? loadBalancerSession)
		: base(ConfigEnums.LoginProviderType.None, null, null, null)
	{
	}

	public override void TrackTime()
	{
	}

	public void Dispose()
	{
	}
}
