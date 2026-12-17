using Cysharp.Threading.Tasks;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestNotificationSettings : NetworkPlayFabRequest<NetworkResultEmpty>
{
	public bool IsNotificationEnable { get; private set; }

	public int TimezoneMinutes { get; private set; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestNotificationSettings(bool isNotificationEnable, int timezoneMinutes, int attempts, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
