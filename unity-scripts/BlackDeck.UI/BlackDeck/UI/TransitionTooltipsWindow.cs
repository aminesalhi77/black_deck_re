using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TransitionTooltipsWindow : AnimationTopBarBaseWindow<TransitionTooltipsWindowData>, ITransitionTooltipsWindow
{
	public const string Localization = "Windows.TransitionTooltips.";

	[Space]
	[SerializeField]
	private TMP_Text labelText;

	[SerializeField]
	private TMP_Text infoText;

	[SerializeField]
	private GodCard godCard;

	[SerializeField]
	private GameObject godState;

	[SerializeField]
	private TransitionCardInfo fragmentSummon;

	[SerializeField]
	private DefaultButton infoButton;

	[SerializeField]
	private GameObject cardState;

	[Space]
	[SerializeField]
	private GameObject cardSkinState;

	[SerializeField]
	private CardSkinItem cardSkinItem;

	[SerializeField]
	[Space]
	private GameObject buttonState;

	[SerializeField]
	private GameObject lineState;

	[SerializeField]
	private GameObject scrollState;

	[Space]
	[SerializeField]
	private EffectScroll scroll;

	private IFeatureTransitionTooltips _featureTransitionTooltips;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureCardSkins _featureCardSkins;

	private readonly HashSet<ConfigEnums.TransitionTooltipItemType> _itemTypes;

	private readonly List<PoolElement> _items;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public bool IsEmptyState => false;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public void SetEmptyState()
	{
	}

	public TransitionTooltipItem AddItem(string spriteName, string text, Action<RectTransform> action, ConfigEnums.TransitionTooltipItemType type = ConfigEnums.TransitionTooltipItemType.None)
	{
		return null;
	}

	public TransitionTooltipItem AddLockItem(string spriteName, string text, string id, IRankLock lockConfig, ConfigEnums.TransitionTooltipItemType type = ConfigEnums.TransitionTooltipItemType.None)
	{
		return null;
	}

	public void AddShopPackCategory(string packCategory)
	{
	}

	public void AddShopPackElement(string packId)
	{
	}

	public void AddConvertCategory(string convertCategory)
	{
	}

	public void AddConverterItemElement(IConfigConverterItem converterItem)
	{
	}

	public void AddAdsItem(string spriteName, string text, bool isAvailable, bool isAdTicket, IConfigAdRewardsBattleRewardLoot rewardConfig, Action<RectTransform> action, ConfigEnums.TransitionTooltipItemType type = ConfigEnums.TransitionTooltipItemType.None)
	{
	}

	private void AddAdsItem(string spriteName, string text, bool isAvailable, bool isAdTicket, Action<RectTransform> action)
	{
	}

	public bool IsEmptyItems()
	{
		return false;
	}

	public bool IsContainItemType(ConfigEnums.TransitionTooltipItemType type)
	{
		return false;
	}

	public void OnInfoClick()
	{
	}

	public void SetupCardSkinState(IConfigCardSkin configCardSkin)
	{
	}

	public void SetupCardSkinNoSourceState(IConfigCardSkin configCardSkin)
	{
	}

	private void SetupCardSkinItem(IConfigCardSkin configCardSkin)
	{
	}

	private void CardSkinItemButtonAction(IConfigCardSkin configCardSkin)
	{
	}

	private void RewardedVideoShowedHandler(IReadOnlyList<IDataModelItem> rewards, IReadOnlyList<IDataModelItem> applyRewards)
	{
	}

	private void SetCardInfo(IConfigCard cardConfig)
	{
	}

	private void Clear()
	{
	}

	private void ShowLockInfoPopUp(IRankLock lockConfig, RectTransform rect, string id)
	{
	}

	protected override void ResetWindow()
	{
	}

	private void AddItem(PoolElement item)
	{
	}

	private void AddItemType(ConfigEnums.TransitionTooltipItemType type)
	{
	}

	private void AddNotEnoughAdReward(ConfigEnums.ResourceType resourceType)
	{
	}
}
