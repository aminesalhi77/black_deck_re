using Cysharp.Threading.Tasks;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestBackendLink : NetworkPlayFabRequest<NetworkResultEmpty>
{
	private string Id { get; }

	private string Token { get; }

	private bool Delete { get; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestBackendLink(string id, string token, bool delete, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
