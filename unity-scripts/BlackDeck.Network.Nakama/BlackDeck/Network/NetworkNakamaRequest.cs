namespace BlackDeck.Network;

internal abstract class NetworkNakamaRequest<TResult> : NetworkNakamaRequestNoContext<TResult> where TResult : notnull, INetworkResult
{
	protected readonly NetworkNakamaContext context;

	protected NetworkNakamaRequest(NetworkNakamaContext context)
	{
	}
}
