using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class OfferDynamicPanel : PoolElement
{
	[CompilerGenerated]
	private Action m_OnCloseOffer;

	[SerializeField]
	private GameObject offerState;

	[SerializeField]
	private GameObject doubleOfferState;

	[SerializeField]
	private GameObject chainOfferState;

	[SerializeField]
	private GameObject calendarOfferState;

	[SerializeField]
	private GameObject multiOfferState;

	[SerializeField]
	private GameObject noAdsOfferState;

	[SerializeField]
	private OfferPanel offerPanel;

	[SerializeField]
	private DoubleOfferPanel doubleOfferPanel;

	[SerializeField]
	private ChainOfferPanel chainOfferPanel;

	[SerializeField]
	private CalendarOfferPanel calendarOfferPanel;

	[SerializeField]
	private MultiOfferPanel multiOfferPanel;

	[SerializeField]
	private NoAdsOfferPanel noAdsOfferPanel;

	[SerializeField]
	private MoneyBoxOfferPanel moneyBoxOfferPanel;

	[SerializeField]
	private BattlePassOfferPanel premiumBattlePassOfferPanel;

	[SerializeField]
	private BattlePassOfferPanel defaultBattlePassOfferPanel;

	[SerializeField]
	private ProgressionOfferPanel progressionOfferPanel;

	[SerializeField]
	private GrowthFundOfferPanel growthFundOfferPanel;

	private IFeatureOffers _featureOffers;

	private IDataOfferActive _progress;

	private DataTypes.SourceType _source;

	private IOfferConfig _config;

	private Vector2 _defaultRectSize;

	public string? OfferId => null;

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnCreate()
	{
	}

	public void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	public void Refresh()
	{
	}

	public float GetActiveOfferHeight()
	{
		return 0f;
	}

	private void UpdateActiveOffers()
	{
	}

	private void OnClose()
	{
	}
}
