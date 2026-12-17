using Cysharp.Threading.Tasks;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestAccountInfo : NetworkPlayFabRequest<NetworkResultAccountInfo>
{
	public override string AnalyticsName => null;

	public NetworkPlayFabRequestAccountInfo(NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultAccountInfo> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
