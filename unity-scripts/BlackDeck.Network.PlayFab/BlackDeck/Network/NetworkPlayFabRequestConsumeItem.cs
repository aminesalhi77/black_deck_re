using Cysharp.Threading.Tasks;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestConsumeItem : NetworkPlayFabRequest<NetworkResultConsumeItem>
{
	public string ItemInstanceId { get; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestConsumeItem(string itemInstanceId, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultConsumeItem> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
