namespace BlackDeck.Network;

public class PurchaseValidationSeenBefore : NotFatalError
{

	[NullableContext(1)]
	public PurchaseValidationSeenBefore(string description) { }

}

