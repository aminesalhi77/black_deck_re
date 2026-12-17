namespace BlackDeck.Network;

public class GuildUnableSetChampion : NotFatalError
{

	[NullableContext(1)]
	public GuildUnableSetChampion(string description) { }

}

