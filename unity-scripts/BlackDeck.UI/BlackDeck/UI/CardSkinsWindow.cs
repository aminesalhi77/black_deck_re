using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public sealed class CardSkinsWindow : BaseWindowWithData<CardSkinsWindowData>, ITopPanelWindow
{
	[SerializeField]
	[Space]
	private TopPanel topPanel;

	[SerializeField]
	[Space]
	private TMP_Text titleText;

	[SerializeField]
	[Space]
	private EffectScroll scroll;

	[SerializeField]
	private VerticalLayoutGroup scrollContentLayoutGroup;

	[SerializeField]
	[Space]
	private GameObject emptySkinPanel;

	[SerializeField]
	[Space]
	private TMP_Text strenghtTotalStatsText;

	[SerializeField]
	private TMP_Text critDamageTotalStatsText;

	[SerializeField]
	private TMP_Text critRateTotalStatsText;

	[SerializeField]
	private TMP_Text antiCritDamageTotalStatsText;

	[SerializeField]
	private TMP_Text antiCritRateTotalStatsText;

	private IAssets _assets;

	private ILocalization _localization;

	private IFeatureDungeons _featureDungeons;

	private IFeatureCardSkins _featureCardSkins;

	private IFeatureCardCollection _featureCardCollection;

	private CardSkinPanel _defaultSkinPanel;

	private readonly List<CardSkinPanel> _cardSkinPanels;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void ShowInfoOnClick()
	{
	}

	private void SetupDefaultSkinPanel()
	{
	}

	private void SetupSkinsPanels()
	{
	}

	private void OnCardChanged(IDeckCard deckCard, bool isUpdateAutoEquipDeck)
	{
	}

	private void OnCardSkinChanged()
	{
	}

	private void CheckScroll()
	{
	}

	private void UpdateTotalStatTexts()
	{
	}

	private void UpdateStatText(TMP_Text text, float fullValue, float skinsValue, ConfigEnums.AbilityStatsType statType)
	{
	}

	private void UpdateStatText(TMP_Text text, BigNumber fullValue, BigNumber skinsValue, ConfigEnums.AbilityStatsType statType)
	{
	}
}
