using Cysharp.Threading.Tasks;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestNotificationTokenUpdate : NetworkPlayFabRequest<NetworkResultEmpty>
{
	private string Token { get; set; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestNotificationTokenUpdate(string token, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
