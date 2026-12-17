using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IDailyEventConfig
{
	string EventID { get; }

	int UnlockAtRank { get; }

	string StartDate { get; }

	int CycleHrs { get; }

	int DurationHrs { get; }

	int Priority { get; }

	bool ShowInactive { get; }

	string LocalizeKey { get; }

	string EventBannerImageID { get; }

	string BackgroundInGameImageID { get; }

	Color SubtitleBackColor { get; }

	IReadOnlyList<string> AvailableCardTags { get; }

	IReadOnlyList<ConfigEnums.ResourceType> EventIcons { get; }

	IReadOnlyList<IListDeckCardWrapper> EnemyCards { get; }

	IReadOnlyList<IDataLootEvent> Loot { get; }

	IReadOnlyList<int> RecommendPower { get; }
}
