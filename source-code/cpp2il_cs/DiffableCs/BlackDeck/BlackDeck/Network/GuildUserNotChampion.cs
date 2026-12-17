namespace BlackDeck.Network;

public class GuildUserNotChampion : NotFatalError
{

	[NullableContext(1)]
	public GuildUserNotChampion(string description) { }

}

