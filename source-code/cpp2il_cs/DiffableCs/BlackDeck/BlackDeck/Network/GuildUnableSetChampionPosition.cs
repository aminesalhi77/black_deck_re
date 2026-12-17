namespace BlackDeck.Network;

public class GuildUnableSetChampionPosition : NotFatalError
{

	[NullableContext(1)]
	public GuildUnableSetChampionPosition(string description) { }

}

