using System;
using System.Runtime.CompilerServices;
using Coffee.UIEffects;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class MoneyBoxOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private new Action m_OnCloseOffer;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private UIGradient background;

	[SerializeField]
	private MoneyBoxProgressBar progressBar;

	[SerializeField]
	private GameObject timerState;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private GameObject saleState;

	[SerializeField]
	private TMP_Text oldPriceText;

	[SerializeField]
	private TMP_Text saleText;

	[SerializeField]
	private GameObject buyButtonActiveState;

	[SerializeField]
	private GameObject buyButtonInactiveState;

	private IFeatureIAP _featureIAP;

	private IFeatureTimer _featureTimer;

	private IFeatureMoneyBox _featureMoneyBox;

	private IEventTime _eventTime;

	private const string LoadingKey = "Windows.Offers.Loading";

	private const string FormatGem = "<sprite name=Gem> {0}";

	private const string FormatCoin = "<sprite name=Coin> {0}";

	private const string PiggyBankIdString = "piggy_bank";

	private const string PiggyBankKey = "PiggyBank";

	private bool _isActive;

	public new event Action OnCloseOffer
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

	public override void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	private void UpdateTimer()
	{
	}

	public void OnBuyTap()
	{
	}

	private void ShowInfo(RectTransform rect, string id)
	{
	}
}
