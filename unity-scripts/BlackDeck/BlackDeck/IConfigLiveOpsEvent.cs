using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IConfigLiveOpsEvent
{
	string EventId { get; }

	bool IsActive { get; }

	ConfigEnums.LiveOpsEventType EventType { get; }

	string GroupId { get; }

	bool IsTournament { get; }

	bool IsGodsEvent { get; }

	bool IsNewbieEvent { get; }

	IReadOnlyList<IConfigRulesTableRow> RulesTable { get; }

	IReadOnlyList<IConfigLiveOpsLeaderboard> Leaderboard { get; }

	IReadOnlyList<IConfigMission> Missions { get; }

	IConfigLiveOpsSummon SummonConfig { get; }

	IConfigLiveOpsBattlePass BattlePassConfig { get; }

	IConfigLiveOpsBotsTable BotsTableConfig { get; }

	IDataLootConfig Loot { get; }

	IConfigTempleRaiding TempleRaiding { get; }

	IConfigShop? Shop { get; }

	IConfigTrophyRoad? TrophyRoad { get; }

	IConfigSeason? Season { get; }

	DateTime AnnouncementTime { get; }

	DateTime StartTime { get; }

	DateTime EndTime { get; }

	DateTime CalculatingResultsTime { get; }

	DateTime PostLeaderboardTime { get; }

	string LocalizationKey { get; }

	string ListImage { get; }

	string PopupImage { get; }

	string EventIcon { get; }

	string EventPointsIcon { get; }

	string SummonType { get; }

	int MinActiveDay { get; }

	int MinRank { get; }

	int MinStage { get; }

	int MinDeckPower { get; }

	bool Exist6StarsCard { get; }

	DataTypes.Leagues MinArenaLeague { get; }

	int LeaderboardSize { get; }

	Color BackListImageColor { get; }

	int Counter { get; }

	float Multiplier { get; }

	string? EventCurrencyCategory { get; }

	ConfigEnums.ResourceType EventCurrencyResourceType { get; }

	string SubId { get; }

	int Version { get; }

	string ShopEventId { get; }

	string SoftCurrency { get; }

	List<string> PopUpBlockingEventIds { get; }

	bool IsPopUpBlocked(IConfigLiveOps configLiveOps);

	void SetLiveOpsStartEndTime(string startTime, string endTime, int duration);

	IConfigMission GetMission(string missionId);
}
