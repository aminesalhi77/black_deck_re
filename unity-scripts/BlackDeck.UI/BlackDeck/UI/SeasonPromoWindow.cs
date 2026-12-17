using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SeasonPromoWindow : BaseWindowWithData<SeasonWindowData>
{
	private const string DynamicSuffix = "{eventId}";

	private const string DynamicOrderedTextKey = "Windows.Event.{eventId}.OrderedText";

	private const string DynamicTitleTextKey = "Windows.Event.{eventId}.Title";

	private const string Description1TextKey = "Windows.Season.SeasonCardsLabel";

	private const string Description2TextKey = "Windows.Season.Description2Text";

	private static int MiddleCardAnimation;

	private static int AllCardsAnimation;

	[Header("Texts")]
	[SerializeField]
	private TMP_Text seasonOrderedText;

	[SerializeField]
	private TMP_Text seasonTitleText;

	[SerializeField]
	private TMP_Text seasonDescription1Text;

	[SerializeField]
	private TMP_Text seasonDescription2Text;

	[Header("Graphics")]
	[SerializeField]
	private DownloadImage backgroundImage;

	[Header("Cards")]
	[SerializeField]
	private TMP_Text[] cardNameLabels;

	[SerializeField]
	private SeasonPromoCardUI[] newCards;

	[SerializeField]
	private SeasonSmallPromoCardItem[] promoCards;

	[SerializeField]
	private float cardSequentialAnimationDelay;

	[Header("CTA")]
	[SerializeField]
	private DefaultButton closeButton;

	[SerializeField]
	private DefaultButton seasonCtaButton;

	[Header("Other")]
	[SerializeField]
	private TimerBarUI seasonTimer;

	[SerializeField]
	private Animator cardsAnimator;

	private string _seasonId;

	private ILocalization _localization;

	private IModuleConfigCards _cardConfig;

	private IConfigMain _configMain;

	private IFeatureSeason? _featureSeason;

	private IFeatureLiveOps? _featureLiveOps;

	private const string CardNameColor = "FFD800";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	private void SetupCtaElements()
	{
	}

	private void OnSeasonCtaButtonClicked()
	{
	}

	private void OnCloseButtonClicked()
	{
	}

	private void OnValidate()
	{
	}

	private void UpdateUiElements()
	{
	}

	private void UpdateGraphics(string spriteName)
	{
	}

	private void UpdateNewCards(int currentWeek, ISeasonCardSchedule cardSchedule)
	{
	}

	private void UpdateOldPromoCards(string[] cardIds)
	{
	}

	private void UpdateLocalization()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void OnSmallCardClicked(IConfigCard cardConfig)
	{
	}

	public override void ResetElement()
	{
	}

	private string[] GetCardLocalizedNames(string[] cardIds)
	{
		return null;
	}
}
