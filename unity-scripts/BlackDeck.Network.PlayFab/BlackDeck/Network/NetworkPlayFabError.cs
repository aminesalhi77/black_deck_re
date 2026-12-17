using JetBrains.Annotations;
using PlayFab;

namespace BlackDeck.Network;

public sealed class NetworkPlayFabError : NetworkError
{
	private NetworkPlayFabError(string message, string description)
		: base(null, null)
	{
	}

	public static NetworkError ConstructFrom([NotNull] PlayFabError playFabError, string description = "")
	{
		return null;
	}
}
