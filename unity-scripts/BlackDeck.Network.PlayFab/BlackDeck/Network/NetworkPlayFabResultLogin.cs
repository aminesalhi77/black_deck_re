using PlayFab.ClientModels;

namespace BlackDeck.Network;

public sealed class NetworkPlayFabResultLogin : NetworkResultLogin
{
	public NetworkPlayFabResultLogin(ConfigEnums.LoginProviderType type, string token, LoginResult loginResult)
	{
	}

	public NetworkPlayFabResultLogin(bool isBanned)
	{
	}
}
