namespace BlackDeck;

public static class NetworkGuildExtensions
{
	public static bool IsLimit(this NetworkChatMessageContentFragmentRequest request, string userId)
	{
		return false;
	}
}
