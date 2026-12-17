using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Serialization;

namespace BlackDeck.Config;

[Serializable]
internal class ConfigLiveOpsEvent : IConfigLiveOpsEvent
{
	[FromCsv("%EventID")]
	[SerializeField]
	[JsonIgnore]
	internal string eventId;

	[FromCsv("Active")]
	[SerializeField]
	[JsonProperty("isActive")]
	internal bool active;

	[SerializeField]
	[JsonIgnore]
	[FromCsv("StartTime")]
	internal SerializableDateTimeUtc startTime;

	[SerializeField]
	[FromCsv("Duration")]
	[JsonIgnore]
	internal int duration;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("AnnouncementTime")]
	internal int announcementTime;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("PostLeaderboardDuration")]
	internal int postLeaderboardDuration;

	[SerializeField]
	[FromCsv("EventType")]
	[JsonIgnore]
	internal ConfigEnums.LiveOpsEventType eventType;

	[FromCsv("GroupId")]
	[SerializeField]
	[JsonIgnore]
	internal string groupId;

	[JsonIgnore]
	[FromCsv("IsGodsEvent")]
	[SerializeField]
	internal bool isGodsEvent;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("IsNewbieEvent")]
	internal bool isNewbieEvent;

	[SerializeField]
	[FromCsv("ConfigTable")]
	[JsonIgnore]
	internal string configTable;

	[FromCsv("MinActiveDay")]
	[SerializeField]
	[JsonIgnore]
	internal int minActiveDay;

	[SerializeField]
	[FromCsv("MinRank")]
	[JsonIgnore]
	internal int minRank;

	[JsonIgnore]
	[FormerlySerializedAs("meataData")]
	[SerializeField]
	internal ConfigLiveOpsEventMetaData metaData;

	[JsonIgnore]
	[SerializeField]
	internal List<ConfigRulesTableRow> rulesTable;

	[SerializeField]
	[JsonIgnore]
	internal List<ConfigLiveOpsLeaderboard> leaderboard;

	[SerializeField]
	[JsonIgnore]
	internal List<MissionConfig> missions;

	[SerializeField]
	[JsonIgnore]
	internal DataLootConfig loot;

	[SerializeField]
	[JsonIgnore]
	internal ConfigLiveOpsSummon summon;

	[SerializeField]
	[JsonIgnore]
	internal ConfigLiveOpsBattlePass battlePass;

	[SerializeField]
	[JsonIgnore]
	internal ConfigLiveOpsBotsTable botsTable;

	[SerializeField]
	[JsonIgnore]
	internal ConfigTempleRaiding templeRaiding;

	[SerializeField]
	[JsonIgnore]
	internal ConfigShop configShop;

	[JsonIgnore]
	[SerializeField]
	internal ConfigTrophyRoad trophyRoad;

	[JsonIgnore]
	[SerializeField]
	internal ConfigSeason season;

	[SerializeField]
	[JsonIgnore]
	internal List<string> popUpBlockingEventIds;

	private DateTime _announcementTime;

	private DateTime _endTime;

	private DateTime _calculatingResultsTime;

	private DateTime _postLeaderboardTime;

	private int _calculatingMinutes;

	private IDataPlayer _playerData;

	private Dictionary<string, MissionConfig> _missionsCache;

	[JsonIgnore]
	private IReadOnlyDictionary<string, IDataModelLiveOps> DataModelLiveOps => null;

	[JsonIgnore]
	public string EventId => null;

	[JsonIgnore]
	public bool IsActive => false;

	[JsonIgnore]
	public ConfigEnums.LiveOpsEventType EventType => ConfigEnums.LiveOpsEventType.None;

	[JsonIgnore]
	public string GroupId => null;

	[JsonIgnore]
	public bool IsTournament => false;

	public bool IsGodsEvent => false;

	[JsonIgnore]
	public bool IsNewbieEvent => false;

	[JsonIgnore]
	public IReadOnlyList<IConfigRulesTableRow> RulesTable => null;

	[JsonIgnore]
	public IReadOnlyList<IConfigLiveOpsLeaderboard> Leaderboard => null;

	[JsonIgnore]
	public IReadOnlyList<IConfigMission> Missions => null;

	[JsonIgnore]
	public IConfigLiveOpsSummon SummonConfig => null;

	[JsonIgnore]
	public IConfigLiveOpsBattlePass BattlePassConfig => null;

	[JsonIgnore]
	public IConfigLiveOpsBotsTable BotsTableConfig => null;

	[JsonIgnore]
	public IDataLootConfig Loot => null;

	[JsonIgnore]
	public IConfigTempleRaiding TempleRaiding => null;

	[JsonIgnore]
	public IConfigShop? Shop => null;

	[JsonIgnore]
	public IConfigTrophyRoad? TrophyRoad => null;

	[JsonIgnore]
	public IConfigSeason? Season => null;

	[JsonIgnore]
	public string ShopEventId => null;

	[JsonIgnore]
	public List<string> PopUpBlockingEventIds => null;

	[JsonIgnore]
	public DateTime AnnouncementTime => default;

	[JsonIgnore]
	public DateTime StartTime => default;

	[JsonIgnore]
	public DateTime EndTime => default;

	[JsonIgnore]
	public DateTime CalculatingResultsTime => default;

	[JsonIgnore]
	public DateTime PostLeaderboardTime => default;

	[JsonIgnore]
	public string LocalizationKey => null;

	[JsonIgnore]
	public string ListImage => null;

	[JsonIgnore]
	public string PopupImage => null;

	[JsonIgnore]
	public string EventIcon => null;

	[JsonIgnore]
	public string EventPointsIcon => null;

	[JsonIgnore]
	public string SummonType => null;

	[JsonIgnore]
	public int MinRank => 0;

	[JsonIgnore]
	public int MinStage => 0;

	[JsonIgnore]
	public int MinDeckPower => 0;

	[JsonIgnore]
	public DataTypes.Leagues MinArenaLeague => DataTypes.Leagues.Unknown;

	[JsonIgnore]
	public int LeaderboardSize => 0;

	[JsonIgnore]
	public int MinActiveDay => 0;

	[JsonIgnore]
	public bool Exist6StarsCard => false;

	[JsonIgnore]
	public Color BackListImageColor => default;

	[JsonIgnore]
	public int Counter => 0;

	[JsonIgnore]
	public float Multiplier => 0f;

	[JsonProperty("dateStart")]
	public long StartTimeLong => 0L;

	[JsonProperty("dateEnd")]
	public long EndTimeLong => 0L;

	[JsonProperty("pointsLimit")]
	public int PointsLimit => 0;

	[JsonIgnore]
	public string? EventCurrencyCategory => null;

	[JsonIgnore]
	public ConfigEnums.ResourceType EventCurrencyResourceType => ConfigEnums.ResourceType.Experience;

	[JsonProperty("tryDelete")]
	public bool TryDelete => false;

	public string SubId => null;

	public int Version => 0;

	public string SoftCurrency => null;

	public void Initialize(IDataPlayer playerData, int calculatingMinutes)
	{
	}

	public bool IsPopUpBlocked(IConfigLiveOps configLiveOps)
	{
		return false;
	}

	public void SetLiveOpsStartEndTime(string startTime, string endTime, int duration)
	{
	}

	public IConfigMission GetMission(string missionId)
	{
		return null;
	}
}
