using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildWar", menuName = "ScriptableObject/Guilds/ConfigGuildWar", order = 104)]
public class ConfigGuildWar : BaseConfig, IConfigGuildWar, IConfigServer
{
	[SerializeField]
	[JsonProperty("main")]
	internal ConfigGuildWarMain main;

	[JsonProperty("leagues")]
	[SerializeField]
	internal List<ConfigGuildWarLeague> leagues;

	[JsonProperty("rewards")]
	[SerializeField]
	internal List<ConfigGuildWarReward> rewards;

	[SerializeField]
	[JsonProperty("locations")]
	internal List<ConfigGuildWarMapLocation> locations;

	[SerializeField]
	[JsonProperty("mm_leagues")]
	internal List<ConfigGuildWarLeagueMM> leaguesMM;

	[JsonIgnore]
	[SerializeField]
	internal Color winColor;

	[JsonIgnore]
	[SerializeField]
	internal Color lossColor;

	[SerializeField]
	[JsonIgnore]
	internal Color drawColor;

	[JsonIgnore]
	[SerializeField]
	[Space]
	internal int totalDaysInSeason;

	[JsonIgnore]
	[SerializeField]
	internal int maxSeasonsCount;

	[JsonIgnore]
	[SerializeField]
	internal int minDaysForSeasonReward;

	[JsonIgnore]
	[SerializeField]
	internal int energyCost;

	[JsonIgnore]
	[SerializeField]
	internal int mvpPlacesCount;

	[SerializeField]
	[JsonIgnore]
	internal bool isForceTwoDecks;

	[SerializeField]
	[JsonIgnore]
	internal bool isLockPreviousWeekTab;

	[JsonProperty("maxAttacksCount")]
	[SerializeField]
	internal int maxAttacksCount;

	private string _winColorHex;

	private string _loseColorHex;

	private Dictionary<ConfigEnums.GuildWarPosition, IConfigGuildWarMapLocation> _locationsCache;

	[JsonIgnore]
	public IConfigGuildWarMain Main => null;

	[JsonIgnore]
	public IReadOnlyList<IConfigGuildWarLeague> Leagues => null;

	[JsonIgnore]
	public IReadOnlyList<IConfigGuildWarReward> Rewards => null;

	[JsonIgnore]
	public IReadOnlyList<IConfigGuildWarMapLocation> Locations => null;

	[JsonIgnore]
	public Color WinColor => default;

	[JsonIgnore]
	public Color LossColor => default;

	[JsonIgnore]
	public Color DrawColor => default;

	[JsonIgnore]
	public string WinColorHex => null;

	[JsonIgnore]
	public string LossColorHex => null;

	[JsonIgnore]
	public int TotalDaysInSeason => 0;

	[JsonIgnore]
	public int MaxSeasonsCount => 0;

	[JsonIgnore]
	public int MinDaysForSeasonReward => 0;

	[JsonIgnore]
	public int EnergyCost => 0;

	[JsonIgnore]
	public int MvpPlacesCount => 0;

	[JsonIgnore]
	public bool IsForceTwoDecks => false;

	[JsonIgnore]
	public bool IsLockPreviousWeekTab => false;

	[JsonIgnore]
	public int MaxAttacksCount => 0;

	[JsonProperty("totalPoints")]
	public int TotalPoints => 0;

	public string GetLeagueSpriteName(ConfigEnums.GuildWarLeague league)
	{
		return null;
	}

	public IReadOnlyList<IDataLootConfig> GetGuildDailyLootConfig(ConfigEnums.GuildWarLeague league, ConfigEnums.GuildWarReward rewardType)
	{
		return null;
	}

	public IReadOnlyList<IDataLootConfig> GetGuildDailyMvpLootConfig(ConfigEnums.GuildWarLeague league, bool isAttack, int position)
	{
		return null;
	}

	public IReadOnlyList<IConfigGuildWarReward> GetGuildWeeklyRewardConfig(ConfigEnums.GuildWarLeague league)
	{
		return null;
	}

	public IReadOnlyList<IDataLootConfig> GetGuildWeeklyLootConfig(ConfigEnums.GuildWarLeague league, int position)
	{
		return null;
	}

	public IConfigGuildWarLeague GetLeagueConfig(ConfigEnums.GuildWarLeague league)
	{
		return null;
	}

	public IReadOnlyList<IConfigGuildWarReward> GetMvpRewardConfig(ConfigEnums.GuildWarLeague league, ConfigEnums.GuildWarReward rewardType)
	{
		return null;
	}

	public IConfigGuildWarMapLocation GetMapLocation(ConfigEnums.GuildWarPosition position)
	{
		return null;
	}

	public JToken GetServerJson()
	{
		return null;
	}
}
