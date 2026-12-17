using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DailyEventConfig : IDailyEventConfig
{
	[SerializeField]
	private string eventID;

	[SerializeField]
	[Space]
	private int unlockAtRank;

	[SerializeField]
	[Space]
	private string startDate;

	[SerializeField]
	private int cycleHrs;

	[SerializeField]
	private int durationHrs;

	[Space]
	[SerializeField]
	private int priority;

	[Space]
	[SerializeField]
	private bool showInactive;

	[SerializeField]
	[Space]
	private string localizeKey;

	[Space]
	[SerializeField]
	private string eventBannerImageID;

	[SerializeField]
	private string backgroundInGameImageID;

	[SerializeField]
	private Color subtitleBackColor;

	[SerializeField]
	[Space]
	private List<string> availableCardTags;

	[SerializeField]
	private List<ConfigEnums.ResourceType> eventIcons;

	[SerializeField]
	private List<ListDeckCardWrapper> enemyCards;

	[SerializeField]
	private List<DataLootEvent> loot;

	[SerializeField]
	private List<int> recommendPower;

	public string EventID => null;

	public int UnlockAtRank => 0;

	public string StartDate => null;

	public int CycleHrs => 0;

	public int DurationHrs => 0;

	public int Priority => 0;

	public bool ShowInactive => false;

	public string LocalizeKey => null;

	public string EventBannerImageID => null;

	public string BackgroundInGameImageID => null;

	public Color SubtitleBackColor => default;

	public IReadOnlyList<string> AvailableCardTags => null;

	public IReadOnlyList<ConfigEnums.ResourceType> EventIcons => null;

	public IReadOnlyList<IListDeckCardWrapper> EnemyCards => null;

	public IReadOnlyList<IDataLootEvent> Loot => null;

	public IReadOnlyList<int> RecommendPower => null;

	public DailyEventConfig(string eventID, int unlockAtRank, string startDate, int cycleHrs, int durationHrs, int priority, bool showInactive, string localizeKey, string eventBannerImageID, string backgroundInGameImageID, Color subtitleBackColor, List<string> availableCardTags, List<ConfigEnums.ResourceType> eventIcons, List<ListDeckCardWrapper> enemyCards, List<DataLootEvent> loot, List<int> recommendPower)
	{
	}
}
