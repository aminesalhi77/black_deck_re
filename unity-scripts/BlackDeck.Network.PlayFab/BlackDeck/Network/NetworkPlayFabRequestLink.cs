using Cysharp.Threading.Tasks;
using JetBrains.Annotations;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestLink : NetworkPlayFabRequest<NetworkResultEmpty>
{
	public ConfigEnums.LoginProviderType ProviderType { get; }

	public string Token { get; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestLink(ConfigEnums.LoginProviderType providerType, [NotNull] string token, [NotNull] NetworkPlayFabContext context)
		: base((NetworkPlayFabContext)null)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
