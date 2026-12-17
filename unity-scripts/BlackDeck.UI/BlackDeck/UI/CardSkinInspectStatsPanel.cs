using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public sealed class CardSkinInspectStatsPanel : BaseElement
{
	[SerializeField]
	private GameObject defaultState;

	[SerializeField]
	private GameObject skinState;

	[Space]
	[SerializeField]
	private TMP_Text skinNameText;

	[SerializeField]
	private Image skinBackImage;

	[Space]
	[SerializeField]
	private TMP_Text dedaultSkinDescriptionText;

	[Space]
	[SerializeField]
	private Image skinStateLineImage;

	[SerializeField]
	private Image skinStateLongLineImage;

	[Space]
	[SerializeField]
	private CardSkinItem cardSkinItem;

	[Space]
	[SerializeField]
	private CardSkinStaticParamPanel firstStatParamPanel;

	[SerializeField]
	private CardSkinStaticParamPanel secondStatParamPanel;

	[Space]
	[SerializeField]
	private CanvasGroup infoPanelCanvasGroup;

	[SerializeField]
	private CanvasGroup ownedPanelCanvasGroup;

	[SerializeField]
	private TMP_Text ownedSkinsText;

	[Space]
	[SerializeField]
	private GameObject maxState;

	[SerializeField]
	private GameObject unAssignState;

	private IDeckCard _deckCard;

	private IConfigCardSkin _cardSkin;

	private ConfigEnums.CardSkinState _cardSkinState;

	private IFeatureCardSkins _featureCardSkins;

	private IFeatureCodex _featureCodex;

	private ILocalization _localization;

	private bool _isDefaultSkin;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void SetupDefaultState(IDeckCard deckCard, ConfigEnums.CardSkinState cardSkinState)
	{
	}

	public void SetupSkinState(IDeckCard deckCard, IConfigCardSkin cardSkin, ConfigEnums.CardSkinState cardSkinState)
	{
	}

	public void SetupSimpleSkinState(IDeckCard deckCard, int level, IConfigCardSkin cardSkin)
	{
	}

	private void SetupSkinName(IConfigCardSkin cardSkin)
	{
	}

	private void CardSkinButtonAction()
	{
	}

	private void DisableButtonStates()
	{
	}

	private void SetupStatParamPanel(CardSkinStaticParamPanel paramPanel, ConfigEnums.AbilityStatsType statType, float value)
	{
	}
}
