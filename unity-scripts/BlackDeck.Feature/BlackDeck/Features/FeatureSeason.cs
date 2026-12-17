using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackDeck.Data;
using BlackDeck.UI;

namespace BlackDeck.Features;

public class FeatureSeason : FeatureBase, IFeatureSeason, IFeature
{
	[CompilerGenerated]
	private Action? m_OnTimerUpdated;

	private IUI _ui;

	private IConfig _config;

	private IAssets _assets;

	private ILocalization _localization;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureTrophyRoad _featureTrophyRoad;

	private IFeatureTimer _featureTimer;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureSummon _featureSummon;

	private SeasonPlayerDataModel _playerDataModel;

	private ISeasonConfigProvider _configProvider;

	private bool _isInitialized;

	private DataFeatureSeason _dataFeatureSeason;

	private Dictionary<string, int> _shownNewWeekPopUps
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public event Action? OnTimerUpdated
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnInitialized()
	{
	}

	public void OpenSeasonTrophyRoadWindow(string seasonId)
	{
	}

	public bool OpenSeasonTrophyRoadInfo(string seasonId, string trophyRoadId)
	{
		return false;
	}

	public void OpenSeasonBattlePassWindow(string seasonId)
	{
	}

	public void OpenSeasonSummonWindow(string seasonId)
	{
	}

	public void OpenSeasonEventHubWindow(string seasonId)
	{
	}

	public void OpenSeasonPromoWindow(string seasonId)
	{
	}

	public void OpenSeasonPromoWindow(string seasonId, int order, ConfigEnums.WindowOpenWhen condition)
	{
	}

	public string GetTimerText(string? seasonId)
	{
		return null;
	}

	public IConfigSeason GetSeasonConfig(string seasonId)
	{
		return null;
	}

	public void OpenCardInfo(IConfigCard cardConfig)
	{
	}

	public IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek)
	{
		return null;
	}

	public IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId)
	{
		return null;
	}

	public IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek)
	{
		return null;
	}

	public bool IsSeasonActiveAndUnlocked(string? eventId)
	{
		return false;
	}

	public void OpenSeasonNewWeekPopUp(string seasonId)
	{
	}

	private SeasonNewWeekWindowData GetSeasonNewWeekPopUpData(string seasonId)
	{
		return null;
	}

	private bool IsNewWeekPopUpAvailable(string seasonId)
	{
		return false;
	}

	public int? GetCurrentWeek(string seasonId)
	{
		return null;
	}

	private void UpdateTimer()
	{
	}

	private IConfigLiveOpsEvent GetActiveSeasonEventConfig(string seasonId, ConfigEnums.LiveOpsEventType eventType)
	{
		return null;
	}

	private SeasonWindowData GetSeasonWindowData(string seasonId)
	{
		return null;
	}

	private Dictionary<string, int> GetNewWeekPopUpSavedData()
	{
		return null;
	}

	private void SaveNewWeekPopUpSavedData()
	{
	}
}
