using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public sealed class CardSkinSacrificePopUp : BaseWindowWithData<CardSkinSacrificePopUpData>
{
	[SerializeField]
	[Space]
	private TMP_Text resetDescriptionText;

	[SerializeField]
	[Space]
	private EffectScroll scroll;

	[SerializeField]
	private LayoutElement scrollLayoutElement;

	[SerializeField]
	private RectTransform skinsPanelRect;

	[SerializeField]
	[Space]
	private GameObject dontShowCheckState;

	[Space]
	[SerializeField]
	private GameObject resourcesPanelInfoState;

	[Space]
	[SerializeField]
	private ResourcePanel[] resourcePanels;

	private bool _dontShowValue;

	private readonly List<CardSkinItem> _cardSkinItems;

	private IAssets _assets;

	private ILocalization _localization;

	private IFeatureCardSkins _featureCardSkins;

	private const string ReturnAmountFormat = "+{0}";

	private const int SkinsInRow = 3;

	private const int HeightWithResourcePanel = 890;

	private const int HeightWithoutResourcePanel = 730;

	private const int DefaultScrollLayoutHeight = 1000;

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

	public void OkTap()
	{
	}

	public void OnDontShowTap()
	{
	}

	private void UpdateDontShowValue()
	{
	}

	private void SetupReturnResources()
	{
	}

	private void CardSkinButtonAction(IConfigCardSkin cardSkin)
	{
	}
}
