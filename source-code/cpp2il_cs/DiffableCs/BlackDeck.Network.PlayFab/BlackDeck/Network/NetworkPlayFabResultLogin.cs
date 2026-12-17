namespace BlackDeck.Network;

public sealed class NetworkPlayFabResultLogin : NetworkResultLogin
{

	[NullableContext(1)]
	public NetworkPlayFabResultLogin(LoginProviderType type, string token, LoginResult loginResult) { }

	public NetworkPlayFabResultLogin(bool isBanned) { }

}

