using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SeasonNewWeekWindow : BaseWindowWithData<SeasonNewWeekWindowData>, ILocalizable
{
	[Header("Texts")]
	[SerializeField]
	private TMP_Text seasonOrderedText;

	[SerializeField]
	private TMP_Text seasonTitle;

	[SerializeField]
	private TMP_Text weekLabel;

	[SerializeField]
	private TMP_Text weeklyCardsLabel;

	[SerializeField]
	private TMP_Text dontMissOutLabel;

	[SerializeField]
	private TMP_Text[] cardNameLabels;

	[SerializeField]
	[Header("Cards")]
	private SeasonPromoCardUI[] newCards;

	[SerializeField]
	[Header("Graphics")]
	private DownloadImage backgroundImage;

	[Header("CTA")]
	[SerializeField]
	private DefaultButton closeButton;

	[SerializeField]
	private DefaultButton seasonCtaButton;

	[Header("Other")]
	[SerializeField]
	private TimerBarUI seasonTimer;

	private ILocalization _localization;

	private IAssets _assets;

	private IUI _ui;

	private IFeatureSeason _featureSeason;

	private IFeatureSummon _featureSummon;

	private string _seasonId;

	private string _summonType;

	private const string DynamicSuffix = "{eventId}";

	private const string DynamicOrderedTextKey = "Windows.Event.{eventId}.OrderedText";

	private const string DynamicTitleTextKey = "Windows.Event.{eventId}.Title";

	private const string DontMissOutLabelKey = "Windows.Season.NewWeek.DontMissOutLabel";

	private const string SeasonWeekLabelKey = "Windows.Season.NewWeek.WeekLabel";

	private const string SeasonWeekCardsLabelKey = "Windows.Season.NewWeek.WeekCardsLabel";

	private const string CardNameColor = "FFD800";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	public override void ResetElement()
	{
	}

	private void OnValidate()
	{
	}

	private void UpdateUiElements()
	{
	}

	private void SetupCtaElements()
	{
	}

	private void OnCloseButtonClicked()
	{
	}

	private void OnSeasonCtaButtonClicked()
	{
	}

	private void UpdateGraphics(string spriteName)
	{
	}

	private void UpdateNewCards(int currentWeek, ISeasonCardSchedule cardSchedule)
	{
	}

	private void UpdateLocalization()
	{
	}

	private void OnTimerUpdated()
	{
	}

	public LocalizationValidationResult ValidateLocalizations(ILocalization localization)
	{
		return null;
	}
}
