using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SummonCardUI : SummonCardBaseUI
{
	[Space]
	[SerializeField]
	private AttackTypeIcon? attackTypeIcon;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[Space]
	[SerializeField]
	private CanvasGroup mainCanvasGroup;

	[SerializeField]
	[Space]
	private CanvasGroup cardLight;

	[SerializeField]
	private CanvasGroup cardLightGold;

	[SerializeField]
	private CanvasGroup cardLightFoil;

	[SerializeField]
	private CanvasGroup cardLightUncommon;

	[SerializeField]
	private CanvasGroup cardLightRare;

	[SerializeField]
	private CanvasGroup cardLightEpic;

	[SerializeField]
	private CanvasGroup cardLightLegendary;

	[SerializeField]
	[Space]
	private GameObject? abilitiesIconBar;

	[SerializeField]
	private List<DownloadImage>? abilitiesIcons;

	[SerializeField]
	protected DownloadImage patternIcon;

	[SerializeField]
	private TMP_Text strengthText;

	[SerializeField]
	protected SummonCardInfoPanel summonCardInfoPanel;

	private IConfigCard _cardConfig;

	private IDeckCard _deckCard;

	private int _id;

	private SummonSnapScroll _scroll;

	private bool _isLevelCapPreview;

	private Tween _gateTween;

	protected override bool RarityFrameVisible()
	{
		return false;
	}

	public void Setup(IConfigCard cardConfig, int id = -1, SummonSnapScroll scroll = null, bool isLevelCapped = true, bool isRarityLabel = false)
	{
	}

	public override void Setup(ISummonItem summonItem, int id = -1, SummonSnapScroll scroll = null, bool isFoil = false, bool isLevelCapped = true, bool showUpgrade = false, bool showName = true, bool simpleIcon = false, bool isRarityLabel = false)
	{
	}

	private void SetupDeckCard(IDeckCard deckCard, bool isRarityLabel)
	{
	}

	protected virtual void SetupStars(int rarity)
	{
	}

	private void SetupAbilitiesIcons(IReadOnlyList<IConfigAbilityBase> abilities)
	{
	}

	protected virtual void SetupAttackPattern(IDeckCard deckCard)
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

	public override void HideBySummoningGate(bool fast = false)
	{
	}

	public void SetSummonLight()
	{
	}

	private void ResetLight()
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
}
