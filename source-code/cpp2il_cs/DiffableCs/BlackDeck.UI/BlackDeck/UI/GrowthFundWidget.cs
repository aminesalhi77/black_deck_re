namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GrowthFundWidget : MonoBehaviour
{
	[SerializeField]
	private bool needPopUp; //Field offset: 0x20
	private IDataOfferActive _growthFundOffer; //Field offset: 0x28
	private IFeatureOffers _featureOffers; //Field offset: 0x30
	private OfferDisplayArea _displayArea; //Field offset: 0x38

	public IDataOfferActive GrowthFundOffer
	{
		 get { } //Length: 8
	}

	public GrowthFundWidget() { }

	public IDataOfferActive get_GrowthFundOffer() { }

	private IDataOfferActive GetGrowthFundOffer() { }

	private void OnOffersChangedHandler() { }

	public void OpenGrowthFundOffer() { }

	public void Reset() { }

	public void Setup(OfferDisplayArea displayArea) { }

	private void UpdateOffer() { }

}

