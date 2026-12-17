namespace BlackDeck.Features;

public class FeatureCustomOfferBehaviour : FeatureBase
{
	private IFeatureOffers _featureOffers;

	private IFeatureSubscribe _featureSubscribe;

	public override void OnInitialized()
	{
	}

	public void ShowOfferPopUp(IDataOfferActive offer, ConfigEnums.WindowOpenWhen condition)
	{
	}

	public bool IsActiveOffer(IDataOfferActive offer)
	{
		return false;
	}
}
