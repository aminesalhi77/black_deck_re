namespace BlackDeck.Network;

public class PurchaseValidationFailed : NetworkError
{

	[NullableContext(1)]
	public PurchaseValidationFailed(string description) { }

}

