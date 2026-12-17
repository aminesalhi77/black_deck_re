namespace BlackDeck.Network;

public class GuildMessageNotFound : NotFatalError
{

	[NullableContext(1)]
	public GuildMessageNotFound(string description) { }

}

