namespace BlackDeck.Network;

public class GuildFreePointsAlreadyCollect : NotFatalError
{

	[NullableContext(1)]
	public GuildFreePointsAlreadyCollect(string description) { }

}

