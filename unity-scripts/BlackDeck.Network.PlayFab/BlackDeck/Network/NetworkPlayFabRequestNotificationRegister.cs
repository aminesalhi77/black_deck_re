using Cysharp.Threading.Tasks;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestNotificationRegister : NetworkPlayFabRequest<NetworkResultEmpty>
{
	public string Token { get; private set; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestNotificationRegister(string token, int attempts, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
