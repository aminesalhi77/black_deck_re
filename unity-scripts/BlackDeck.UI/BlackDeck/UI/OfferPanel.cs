using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class OfferPanel : BaseOfferPanel
{
	[SerializeField]
	private GameObject inStockState;

	[SerializeField]
	private TMP_Text inStockText;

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
	private TMP_Text infoText;

	[SerializeField]
	private GameObject buyState;

	[SerializeField]
	private GameObject claimState;

	[SerializeField]
	private GameObject purchasedState;

	[SerializeField]
	private GameObject buyPreviousState;

	[SerializeField]
	private GameObject goShopState;

	[SerializeField]
	private GameObject disableState;

	[SerializeField]
	private GameObject infoState;

	[Space]
	[SerializeField]
	private GameObject imageThemeState;

	[SerializeField]
	private GameObject colorThemeState;

	[SerializeField]
	private GameObject cardSkinThemeState;

	[SerializeField]
	private ImageOfferTheme imageTheme;

	[SerializeField]
	private ColorOfferTheme colorTheme;

	[SerializeField]
	private CardSkinTheme cardSkinTheme;

	[Space]
	[SerializeField]
	private GameObject flashOfferHeaderPanel;

	private IFeatureTimer _featureTimer;

	private BaseOfferTheme _currentTheme;

	private IEventTime _eventTime;

	public ImageOfferTheme ImageTheme => null;

	public override void Setup(IDataOfferActive progress, DataTypes.SourceType source)
	{
	}

	public override void ResetElement()
	{
	}

	public void MergeRewards(IReadOnlyList<IDataOfferActive> groupOffers)
	{
	}

	public void SetDisableState(bool isDisableState)
	{
	}

	private void UpdateInfo()
	{
	}

	private void UpdateTimerState(IDataOfferActive progress)
	{
	}

	private void UpdateTimer()
	{
	}

	private void SetRewards(List<IDataModelItem> rewards)
	{
	}

	private void SetOfferSize()
	{
	}

	private void SetInfoText(List<IDataModelItem> rewards)
	{
	}

	public void GoShopTab()
	{
	}

	public void OnBuyTap()
	{
	}

	private void SetBuyState()
	{
	}

	private void SetClaimState()
	{
	}

	private void SetPurchasedState()
	{
	}

	public void SetBuyPreviousState()
	{
	}

	public void SetGoShopState()
	{
	}
}
