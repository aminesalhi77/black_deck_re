namespace BlackDeck.Network;

public class FragmentHelpNotExist : NotFatalError
{

	[NullableContext(1)]
	public FragmentHelpNotExist(string description) { }

}

