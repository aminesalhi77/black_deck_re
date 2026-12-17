using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SeasonRulesPopUp : BaseWindowWithData<SeasonRulesPopUpData>
{
	[SerializeField]
	private EffectScroll scroll;

	[Header("Cards")]
	[SerializeField]
	private SeasonSmallPromoCardItem[] promoCards;

	[SerializeField]
	private SummonCardBaseUI[] newCards;

	[Header("Resources")]
	[SerializeField]
	private DownloadImage[] scoreImages;

	[SerializeField]
	private DownloadImage[] chipImages;

	[Header("ColorElements")]
	[SerializeField]
	private TrophyRoadLevelItem levelItem;

	[SerializeField]
	private TrophyRoadColorElement[] colorElements;

	[Header("Texts")]
	[SerializeField]
	private TMP_Text scoreText;

	[SerializeField]
	private TMP_Text trophyText;

	private IConfig _config;

	private ILocalization _localization;

	private IFeatureSeason _featureSeason;

	private const string scoreTextKey = "PopUps.Season.RulesPopUp.ScoreText";

	private const string trophyTextKey = "PopUps.Season.RulesPopUp.TrohyText";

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

	private void UpdateNewCards(IReadOnlyList<IConfigCard> cards)
	{
	}

	private void UpdateOldPromoCards(IReadOnlyList<IConfigCard> cards)
	{
	}

	private void OnSmallCardClicked(IConfigCard cardConfig)
	{
	}

	private void SetupGraphics()
	{
	}

	private void LocalizeTexts()
	{
	}
}
