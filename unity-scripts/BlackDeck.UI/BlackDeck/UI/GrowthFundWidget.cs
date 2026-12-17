using UnityEngine;

namespace BlackDeck.UI;

public class GrowthFundWidget : MonoBehaviour
{
	[SerializeField]
	private bool needPopUp;

	private IDataOfferActive _growthFundOffer;

	private IFeatureOffers _featureOffers;

	private DataTypes.OfferDisplayArea _displayArea;

	public IDataOfferActive GrowthFundOffer => null;

	public void Setup(DataTypes.OfferDisplayArea displayArea)
	{
	}

	public void Reset()
	{
	}

	public void OpenGrowthFundOffer()
	{
	}

	private void UpdateOffer()
	{
	}

	private IDataOfferActive GetGrowthFundOffer()
	{
		return null;
	}

	private void OnOffersChangedHandler()
	{
	}
}
