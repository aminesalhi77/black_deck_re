using System;

namespace BlackDeck.UI;

public class SeasonWindowData : WindowData
{
	public IAssets Assets;

	public ILocalization Localization;

	public IFeatureSeason FeatureSeason;

	public IFeatureLiveOps FeatureLiveOps;

	public IModuleConfigCards CardConfig;

	public IConfigMain ConfigMain;

	public ISeasonCardSchedule SeasonCardSchedule;

	public int CurrentWeek;

	public string[] NewCards;

	public string[] OldPromoCards;

	public string EventId { get; }

	public string BgImage { get; set; }

	public Action? OnStartSeasonButtonClick { get; }

	public SeasonWindowData(string eventId, IConfigSeason seasonConfig, IAssets assets, ILocalization localization, IModuleConfigCards cardConfig, IConfigMain configMain, IFeatureSeason featureSeason, IFeatureLiveOps featureLiveOps, ISeasonCardSchedule seasonCardSchedule, int currentWeek, Action? onStartSeasonButtonClick = null)
	{
	}
}
