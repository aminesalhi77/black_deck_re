namespace BlackDeck.Feature;

public class ExternalPaymentService : FeatureBase
{

	public bool IsAvailable
	{
		 get { } //Length: 108
	}

	public ExternalPaymentService() { }

	public bool get_IsAvailable() { }

	[NullableContext(2)]
	public SelectorPaymentServicePopUp ShowSelector(string productId, string offerId, string placement) { }

}

