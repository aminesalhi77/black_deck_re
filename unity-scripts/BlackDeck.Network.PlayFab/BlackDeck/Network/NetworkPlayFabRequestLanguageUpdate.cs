using Cysharp.Threading.Tasks;
using JetBrains.Annotations;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestLanguageUpdate : NetworkPlayFabRequest<NetworkResultEmpty>
{
	private string Language { get; set; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestLanguageUpdate([NotNull] string language, NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
