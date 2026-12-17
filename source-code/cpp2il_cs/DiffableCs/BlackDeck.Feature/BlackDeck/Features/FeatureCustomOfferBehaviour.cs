namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCustomOfferBehaviour : FeatureBase
{
	private IFeatureOffers _featureOffers; //Field offset: 0x10
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x18

	public FeatureCustomOfferBehaviour() { }

	public bool IsActiveOffer(IDataOfferActive offer) { }

	public virtual void OnInitialized() { }

	public void ShowOfferPopUp(IDataOfferActive offer, WindowOpenWhen condition) { }

}

