using Cysharp.Threading.Tasks;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestNotificationSettingsUpdate : NetworkPlayFabRequest<NetworkResultEmpty>
{
	private int TimeZoneShiftMinutes { get; set; }

	private bool DisableNotifications { get; set; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestNotificationSettingsUpdate(bool disableNotifications, int timeZoneShiftMinutes, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
