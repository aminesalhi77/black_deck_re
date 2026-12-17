namespace BlackDeck.Network;

internal abstract class NetworkPlayFabRequest<TResult> : NetworkPlayFabRequestNoContext<TResult> where TResult : notnull, INetworkResult, new()
{
	protected readonly NetworkPlayFabContext context;

	protected NetworkPlayFabRequest(NetworkPlayFabContext context)
	{
	}
}
