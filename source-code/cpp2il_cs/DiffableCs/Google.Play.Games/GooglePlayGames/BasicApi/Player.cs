namespace GooglePlayGames.BasicApi;

public class Player : PlayGamesUserProfile
{

	[NullableContext(1)]
	internal Player(string displayName, string playerId, string avatarUrl) { }

}

