namespace GooglePlayGames.BasicApi;

public class PlayerProfile : PlayGamesUserProfile
{

	[NullableContext(1)]
	internal PlayerProfile(string displayName, string playerId, string avatarUrl, bool isFriend) { }

}

