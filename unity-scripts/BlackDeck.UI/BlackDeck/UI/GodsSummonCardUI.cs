using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GodsSummonCardUI : SummonCardBaseUI
{
	[SerializeField]
	[Space]
	private AttackTypeIcon attackTypeIcon;

	[Space]
	[SerializeField]
	private CanvasGroup mainCanvasGroup;

	[Space]
	[SerializeField]
	private GameObject nameState;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	[Space]
	private CanvasGroup godCardLightGold;

	[SerializeField]
	private CanvasGroup altarCardLightGold;

	[SerializeField]
	[Space]
	private GameObject abilitiesIconBar;

	[SerializeField]
	private List<DownloadImage> abilitiesIcons;

	[SerializeField]
	private TMP_Text strengthText;

	[SerializeField]
	private GameObject newLabel;

	[Space]
	[SerializeField]
	private RectTransform shardIconRect;

	[SerializeField]
	private GodCardState godCardState;

	[SerializeField]
	private AltarCardState altarCardState;

	[SerializeField]
	[Space]
	private GameObject[] altarInactiveItems;

	[SerializeField]
	private Image godShadow;

	[SerializeField]
	private Image altarShadow;

	private IFeatureGods _featureGods;

	private IConfigCard? _cardConfig;

	private IDeckCard? _deckCard;

	private int _id;

	private bool _simpleIcon;

	private bool _isMaxPreview;

	private ISummonItem _summonItem;

	private SummonSnapScroll _scroll;

	private const float GOD_SHARD_ICON_POS = 130f;

	private const float ALTAR_SHARD_ICON_POS = 160f;

	private const float BASE_CARD_SHARD_SIZE = 180f;

	private const float SIMPLE_CARD_SHARD_SIZE = 380f;

	private Tween _gateTween;

	protected override bool RarityFrameVisible()
	{
		return false;
	}

	public override void OnCreate()
	{
	}

	public override void Setup(ISummonItem summonItem, int id = -1, SummonSnapScroll scroll = null, bool isFoil = false, bool isLevelCapped = true, bool showUpgrade = false, bool showName = true, bool simpleIcon = false, bool isRarityLabel = false)
	{
	}

	private void SetupResourcesItem(ConfigEnums.ResourceType resourceType, int amount, int id = -1, SummonSnapScroll scroll = null)
	{
	}

	private void SetupGodShardItem(IConfigCard configCard, int amount, int id = -1, SummonSnapScroll scroll = null, bool _ = false, bool simpleIcon = false)
	{
	}

	private void Setup(IConfigCard cardConfig, int id = -1, SummonSnapScroll scroll = null, int amount = 0, bool simpleIcon = false)
	{
	}

	private void SetupDeckCard(IDeckCard deckCard, int amount = 0)
	{
	}

	protected override void SetupImage(string imageId)
	{
	}

	private void SetupAbilitiesIcons(IReadOnlyList<IConfigAbilityBase> abilities)
	{
	}

	public override void ResetElement()
	{
	}

	public void ShowBySummoningResult()
	{
	}

	public override void ShowBySummoningGate(bool isLight = true)
	{
	}

	private void SetupGodLight()
	{
	}

	private void SetupAltarLight()
	{
	}

	public override void HideBySummoningGate(bool fast = false)
	{
	}

	private void StopGateTween()
	{
	}

	public override void SetActive(bool fast = false)
	{
	}

	public override void SetInactive(bool fast = false)
	{
	}

	public void OnInfoButtonClick()
	{
	}

	public void GoToObject()
	{
	}

	private void SetCardName(string cardName, int amount, bool showShardIcon = false)
	{
	}
}
