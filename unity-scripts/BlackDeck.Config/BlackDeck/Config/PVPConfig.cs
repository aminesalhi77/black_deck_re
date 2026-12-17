using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PVPConfig", menuName = "ScriptableObject/PVPConfig", order = 2)]
internal class PVPConfig : BaseConfig, IConfigPVP, IAutoConfigurable
{
	[Header("PVP Config")]
	[SerializeField]
	private float minPowerMultiplier;

	[SerializeField]
	private float maxPowerMultiplier;

	[Space]
	[SerializeField]
	private float lowerShiftLimit;

	[SerializeField]
	private float upperShiftLimit;

	[Space]
	[SerializeField]
	private int enemyIdsBufferCount;

	[SerializeField]
	private int ratingBottomLine;

	[SerializeField]
	[Space]
	private List<int> leaguePoints;

	[SerializeField]
	private int startCups;

	[SerializeField]
	private int refreshCost;

	[SerializeField]
	private List<ConfigArenaLeague> leagues;

	[SerializeField]
	private ConfigArenaLeagueDp[] arenaLeagueDps;

	[SerializeField]
	private int durationRanking;

	[SerializeField]
	private bool separateRanking;

	[SerializeField]
	private int separateRankingSeconds;

	[SerializeField]
	private int refreshHistoryCount;

	[SerializeField]
	private int leagueLastCount;

	[SerializeField]
	private int maxLogsCount;

	[SerializeField]
	private int dailyLossesCount;

	[Header("PVP Bot deckpower")]
	[SerializeField]
	private float generateBotBasePower;

	[SerializeField]
	private float generateBotTransitionValue;

	[SerializeField]
	private float firstMult;

	[SerializeField]
	private float secondMult;

	[Header("Arena")]
	[SerializeField]
	private int arenaRankingUpdateHours;

	[SerializeField]
	private float enemiesRefreshDelay;

	[SerializeField]
	private string matchmakingStart;

	[SerializeField]
	private int matchmakingCount;

	[SerializeField]
	[Header("Decks")]
	private List<int> leaguesLevel;

	[SerializeField]
	private List<int> leaguesRating;

	[SerializeField]
	private List<double> leaguesPower;

	[SerializeField]
	[Space]
	private List<string> userNames;

	[SerializeField]
	private List<PVPFakeCardRarities> fakeCardRarities;

	[SerializeField]
	private List<string> fakeSets;

	[SerializeField]
	private float fakeLevelRandomFactor;

	[SerializeField]
	private int fakeEquipmentLevelValue;

	[SerializeField]
	private float fakeEquipmentLevelFactor;

	[SerializeField]
	private float fakeEquipmentRarityFactor;

	[SerializeField]
	private float fakeEquipmentRankFactor;

	[Header("Loot")]
	[SerializeField]
	private DataLoots leaguesLoot;

	public float MinPowerMultiplier => 0f;

	public float MaxPowerMultiplier => 0f;

	public float LowerShiftLimit => 0f;

	public float UpperShiftLimit => 0f;

	public int EnemyIdsBufferCount => 0;

	public int RatingBottomLine => 0;

	public IReadOnlyList<int> LeaguePoints => null;

	public IReadOnlyList<IConfigArenaLeague> Leagues => null;

	public IReadOnlyList<IConfigArenaLeagueDp> ArenaLeagueDps => null;

	public int MaxLogsCount => 0;

	public int DailyLossesCount => 0;

	float IConfigPVP.GenerateBotBasePower => 0f;

	float IConfigPVP.GenerateBotTransitionValue => 0f;

	float IConfigPVP.FirstMult => 0f;

	float IConfigPVP.SecondMult => 0f;

	int IConfigPVP.ArenaRankingUpdateHours => 0;

	float IConfigPVP.EnemiesRefreshDelay => 0f;

	bool IConfigPVP.SeparateRanking => false;

	int IConfigPVP.SeparateRankingSeconds => 0;

	public string MatchmakingStart => null;

	public int MatchmakingCount => 0;

	public IReadOnlyList<int> LeaguesLevel => null;

	public IReadOnlyList<int> LeaguesRating => null;

	public IReadOnlyList<double> LeaguesPower => null;

	public IReadOnlyList<string> UserNames => null;

	public IReadOnlyList<IPVPFakeCardRarities> FakeCardRarities => null;

	public IReadOnlyList<string> FakeSets => null;

	public float FakeLevelRandomFactor => 0f;

	public int FakeEquipmentLevelValue => 0;

	public float FakeEquipmentLevelFactor => 0f;

	public float FakeEquipmentRarityFactor => 0f;

	public float FakeEquipmentRankFactor => 0f;

	public IDataLoots LeaguesLoot => null;

	public int StartCups => 0;

	int IConfigPVP.DurationRanking => 0;

	int IConfigPVP.RefreshHistoryCount => 0;

	int IConfigPVP.RefreshCost => 0;

	int IConfigPVP.LeagueLastCount => 0;

	public IConfigArenaLeague GetLeague(DataTypes.Leagues league)
	{
		return null;
	}

	public string GetArenaSeasonChest(DataTypes.Leagues league)
	{
		return null;
	}

	public DataTypes.Leagues GetLeague(int cups)
	{
		return DataTypes.Leagues.Unknown;
	}

	public JToken GetServerJson(string type = null)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
