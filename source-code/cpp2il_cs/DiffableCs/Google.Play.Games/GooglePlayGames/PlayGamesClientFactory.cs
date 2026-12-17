namespace GooglePlayGames;

internal class PlayGamesClientFactory
{

	public PlayGamesClientFactory() { }

	[NullableContext(1)]
	internal static IPlayGamesClient GetPlatformPlayGamesClient() { }

}

