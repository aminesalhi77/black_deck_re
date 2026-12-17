using Cysharp.Threading.Tasks;
using JetBrains.Annotations;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestUpdateAvatar : NetworkPlayFabRequest<NetworkResultEmpty>
{
	public string ImageURL { get; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestUpdateAvatar([NotNull] string imageURL, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
