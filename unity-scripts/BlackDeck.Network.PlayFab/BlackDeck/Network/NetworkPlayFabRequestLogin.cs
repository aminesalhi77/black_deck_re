using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using PlayFab.ClientModels;

namespace BlackDeck.Network;

internal sealed class NetworkPlayFabRequestLogin : NetworkPlayFabRequestNoContext<NetworkResultLogin>
{
	private static readonly GetPlayerCombinedInfoRequestParams InfoRequestParameters;

	public string Token { get; private set; }

	public bool CreateAccount { get; private set; }

	public ConfigEnums.LoginProviderType Type { get; private set; }

	public override string AnalyticsName => null;

	public NetworkPlayFabRequestLogin(ConfigEnums.LoginProviderType type, [NotNull] string token, bool createAccount)
	{
	}

	protected override void SendInternal(UniTaskCompletionSource<NetworkResultLogin> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError)
	{
	}
}
