using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildShopElement : PoolElement
{
	[SerializeField]
	private GameItem gameItem;

	[SerializeField]
	[Space]
	private GameObject buyButtonState;

	[SerializeField]
	private GameObject claimFreeButtonState;

	[SerializeField]
	private GameObject levelLockButtonState;

	[SerializeField]
	private GameObject limitLockButtonState;

	[Space]
	[SerializeField]
	private RectTransform levelLockButtonRect;

	[Space]
	[SerializeField]
	private TMP_Text limitText;

	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private TMP_Text resetTimerText;

	[Space]
	[SerializeField]
	private CanvasGroup lockCanvasGroup;

	private IFeatureTimer _featureTimer;

	private IFeatureGuilds _featureGuilds;

	private GuildShopDynamicController _gridController;

	private IConfigGuildShopSlot _configGuildShopSlot;

	private IDataModelItem _lootItem;

	private GuildShopConfirmPurchasePopUp _popUp;

	private const string _localizeWindowsKey = "Windows.Guilds.GuildShop.";

	private const string _priceFormat = "<sprite name={0}> {1}";

	public override void OnCreate()
	{
	}

	public void Setup(GuildShopDynamicController controller)
	{
	}

	public override void ResetElement()
	{
	}

	public void BuyButtonOnClick()
	{
	}

	private void OnTimerUpdated()
	{
	}
}
