using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class CardSkinsInspectPopUp : BaseWindowWithData<CardSkinsInspectPopUpData>
{
	[Space]
	[SerializeField]
	private TMP_Text titleText;

	[Space]
	[SerializeField]
	private EffectScroll scroll;

	private CardSkinInspectPanel _defaultSkinPanel;

	private readonly List<CardSkinInspectPanel> _cardSkinInspectPanels;

	private ConfigEnums.CardSkinState _skinState;

	private IAssets _assets;

	private IFeatureCardSkins _featureCardSkins;

	private const int MaxVisibleElements = 4;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void SetupDefaultSkinPanel(ConfigEnums.CardSkinState skinState)
	{
	}

	private void SetupSkinsPanels(IReadOnlyList<IConfigCardSkin> cardSkinsConfigs, ConfigEnums.CardSkinState skinState)
	{
	}

	private void SetupSimpleSkinPanels()
	{
	}

	private void CheckScroll()
	{
	}

	private void OnCardSkinChanged()
	{
	}
}
