using Cysharp.Threading.Tasks;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestUpdateDisplayName : NetworkPlayFabRequest<NetworkResultEmpty>
{
	public string Name { get; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestUpdateDisplayName(string name, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
