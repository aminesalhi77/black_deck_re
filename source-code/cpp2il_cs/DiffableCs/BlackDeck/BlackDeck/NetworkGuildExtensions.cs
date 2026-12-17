namespace BlackDeck;

[Extension]
public static class NetworkGuildExtensions
{

	[Extension]
	[NullableContext(1)]
	public static bool IsLimit(NetworkChatMessageContentFragmentRequest request, string userId) { }

}

