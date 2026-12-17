using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelArena : DataRootModelBase, IDataModelArena
{
	[JsonProperty("Cups")]
	internal ObscuredInt cups;

	[JsonProperty("League")]
	internal DataTypes.Leagues league;

	[JsonProperty("Position")]
	internal ObscuredInt position;

	[JsonProperty("IsLeaguesChanged")]
	internal ObscuredBool isLeaguesChanged;

	[JsonProperty("RankingLeague")]
	internal ObscuredInt rankingLeague;

	[JsonProperty("ActiveEnemy")]
	internal DataModelArenaPlayer activeEnemy;

	[JsonProperty("StartsCount")]
	internal ObscuredInt startsCount;

	[JsonProperty("WinHistory")]
	internal List<string> winHistory;

	[JsonProperty("UnclaimedRewards")]
	internal List<DataTypes.Leagues> unclaimedRewards;

	[JsonProperty("CrystalLeagueRewardPosition")]
	internal ObscuredInt crystalLeagueRewardPosition;

	[JsonProperty("LastBattleTimestamp")]
	internal ObscuredLong lastBattleTimestamp;

	[JsonProperty("ListId")]
	internal ObscuredString listId;

	[JsonProperty("LeagueSeasonChestId")]
	internal ObscuredString leagueSeasonChestId;

	[JsonProperty("cml")]
	internal Dictionary<int, ObscuredInt> completedMissionsLeagues;

	[JsonProperty("umr")]
	internal Dictionary<int, ObscuredInt> unclaimedMissionsRewards;

	[JsonProperty("Version")]
	internal ObscuredString version;

	[JsonIgnore]
	internal List<DataModelArenaPlayer> Leaderboard;

	[JsonIgnore]
	internal Dictionary<string, NetworkGuildInfo> GuildsInfo;

	private DataModelArenaPlayer? _oldActiveEnemy;

	[ProtoMember(1, Name = "cups")]
	[JsonIgnore]
	public int cupsProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "league")]
	public int leagueProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "position")]
	[JsonIgnore]
	public int positionProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "isLeaguesChanged")]
	public bool isLeaguesChangedProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "rankingLeague")]
	[JsonIgnore]
	public int rankingLeagueProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "activeEnemy")]
	public DataModelArenaPlayer activeEnemyProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "startsCount")]
	public int startsCountProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(8, Name = "winHistory")]
	[JsonIgnore]
	public List<string> winHistoryProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(9, Name = "unclaimedRewards")]
	[JsonIgnore]
	public IList<int> unclaimedRewardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(10, Name = "crystalLeagueRewardPosition")]
	[JsonIgnore]
	public int crystalLeagueRewardPositionProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(11, Name = "lastBattleTimestamp")]
	public long lastBattleTimestampProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(12, Name = "listId")]
	[JsonIgnore]
	public string listIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(13, Name = "leagueSeasonChestId")]
	public string leagueSeasonChestIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(14, Name = "completedMissionsLeagues")]
	public IDictionary<int, int> completedMissionsLeaguesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(15, Name = "unclaimedMissionsRewards")]
	[JsonIgnore]
	public IDictionary<int, int> unclaimedMissionsRewardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(16, Name = "version")]
	[JsonIgnore]
	public string versionProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	int IDataModelArena.Cups => 0;

	[JsonIgnore]
	DataTypes.Leagues IDataModelArena.League => DataTypes.Leagues.Unknown;

	[JsonIgnore]
	int IDataModelArena.Position => 0;

	[JsonIgnore]
	IDataModelArenaPlayer IDataModelArena.ActiveEnemy => null;

	[JsonIgnore]
	int IDataModelArena.StartsCount => 0;

	[JsonIgnore]
	bool IDataModelArena.IsLeaguesChanged => false;

	[JsonIgnore]
	int IDataModelArena.RankingLeague => 0;

	[JsonIgnore]
	IReadOnlyList<IDataModelArenaPlayer> IDataModelArena.Leaderboard => null;

	[JsonIgnore]
	Dictionary<string, NetworkGuildInfo> IDataModelArena.GuildsShortInfo => null;

	[JsonIgnore]
	IReadOnlyList<string> IDataModelArena.WinHistory => null;

	[JsonIgnore]
	IReadOnlyList<DataTypes.Leagues> IDataModelArena.UnclaimedRewards => null;

	[JsonIgnore]
	int IDataModelArena.CrystalLeagueRewardPosition => 0;

	[JsonIgnore]
	IReadOnlyDictionary<int, DataTypes.Leagues> IDataModelArena.CompletedMissionsLeagues => null;

	[JsonIgnore]
	IReadOnlyDictionary<int, DataTypes.Leagues> IDataModelArena.UnclaimedMissionsRewards => null;

	[JsonIgnore]
	long IDataModelArena.LastBattleTimestamp => 0L;

	[JsonIgnore]
	string IDataModelArena.ListId => null;

	[JsonIgnore]
	string IDataModelArena.LeagueSeasonChestId => null;

	public bool IsValidDeckCards(IReadOnlyList<IDataModelCard> cards)
	{
		return false;
	}

	public void UpdateActiveEnemy(DataModelArenaPlayer newActiveEnemy)
	{
	}
}
