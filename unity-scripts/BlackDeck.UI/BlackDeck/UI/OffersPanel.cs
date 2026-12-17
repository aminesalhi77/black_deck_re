using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class OffersPanel : BaseElement
{
	[SerializeField]
	private OfferDynamicGrid offerDynamicGrid;

	[SerializeField]
	private RectTransform emptyStateRect;

	[SerializeField]
	private OfferDynamicPanel offerPanel;

	[SerializeField]
	private GameObject offerwallPanel;

	private IFeatureOffers _featureOffers;

	private IFeatureRank _featureRank;

	private DataTypes.SourceType _source;

	private List<OfferDynamic> _offers;

	private const int OfferwallPadding = 237;

	private const int EmptyStatePadding = 2;

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	public Vector2? GetOfferPosition(string offerId)
	{
		return null;
	}

	private void UpdateActiveOffers()
	{
	}

	private void OnBuyOffer(string id, IReadOnlyList<IDataModelItem> items)
	{
	}
}
