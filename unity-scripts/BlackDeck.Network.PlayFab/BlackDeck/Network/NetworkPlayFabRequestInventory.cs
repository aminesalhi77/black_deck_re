using Cysharp.Threading.Tasks;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestInventory : NetworkPlayFabRequest<NetworkResultInventory>
{
	private bool IsAll { get; }

	public override string AnalyticsName => null;

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultInventory> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}

	public NetworkPlayFabRequestInventory(bool isAll, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}
}
