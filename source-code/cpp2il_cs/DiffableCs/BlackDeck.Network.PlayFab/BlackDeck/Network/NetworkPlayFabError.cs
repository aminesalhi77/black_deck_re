namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public sealed class NetworkPlayFabError : NetworkError
{

	private NetworkPlayFabError(string message, string description) { }

	public static NetworkError ConstructFrom(PlayFabError playFabError, string description = "") { }

}

