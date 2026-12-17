using BlackDeck.Features;
using BlackDeck.UI;

namespace BlackDeck.Feature;

public class ExternalPaymentService : FeatureBase
{
	public bool IsAvailable => false;

	public SelectorPaymentServicePopUp? ShowSelector(string productId, string? offerId, string? placement)
	{
		return null;
	}
}
