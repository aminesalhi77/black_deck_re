using Nakama;

namespace BlackDeck.Network;

internal abstract class NetworkNakamaRequestNoContext<TResult> : NetworkRequestBase2<TResult> where TResult : notnull, INetworkResult
{
	protected readonly ILogger logger;

	protected virtual void Retry(int retryNumber, Retry retryInfo)
	{
	}
}
