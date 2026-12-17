namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public sealed class NetworkPlayFabPlayer : NetworkPlayer
{

	public NetworkPlayFabPlayer(LoginResult result) { }

	public NetworkPlayFabPlayer(string id, PlayerProfileModel profile, UserAccountInfo account, Dictionary<String, String> titleData) { }

}

