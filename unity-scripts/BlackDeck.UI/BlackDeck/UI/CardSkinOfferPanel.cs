using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CardSkinOfferPanel : BaseOfferPanel
{
	[SerializeField]
	private Image bgImage;

	[SerializeField]
	private CardSkinNamePanel namePanel;

	[SerializeField]
	private CardSkinItem cardSkinItem;

	[SerializeField]
	private Transform rewardsRoot;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private GameObject saleState;

	[SerializeField]
	private TMP_Text oldPriceText;

	[SerializeField]
	private TMP_Text saleText;

	[SerializeField]
	private GameObject inStockState;

	[SerializeField]
	private TMP_Text inStockText;

	[SerializeField]
	private GameObject timerState;

	[SerializeField]
	private RectTransform buyButtonTransform;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private float buyButtonDefaultY;

	[SerializeField]
	private float buyButtonCentredY;

	private IFeatureTimer _featureTimer;

	private IFeatureCardSkins _featureCardSkins;

	private readonly List<OfferItem> _rewards;

	private IEventTime _eventTime;

	private bool _isInStock;

	private bool _isTimerState;

	private IAssets _assets;

	public override void OnCreate()
	{
	}

	public override void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnBuyTap()
	{
	}

	private void CardSkinItemButtonAction(IConfigCardSkin configCardSkin)
	{
	}

	private void UpdateStockState()
	{
	}

	private void UpdateTimerState(IDataOfferActive progress)
	{
	}

	private void UpdateTimer()
	{
	}
}
