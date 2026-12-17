using System;
using System.Collections.Generic;
using System.Threading;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureArena : IFeature
{
	public enum InitStatus
	{
		None = 0,
		Fail = 1,
		InProgress = 2,
		Done = 3
	}

	InitStatus InitializeStatus { get; }

	bool IsPresetBattlesCompleted { get; }

	IDataModelArenaPlayer Player { get; }

	IDataModelArenaPlayer EnemySelected { get; }

	bool IsPaidRefresh { get; }

	DataTypes.Leagues NewLeague { get; set; }

	int NewDefenceLogCount { get; }

	event Action<bool> OnArenaChanged;

	UniTask<IBaseWindow> ShowArenaWindow(int beginTab = 0);

	IReadOnlyList<IDataModelArenaPlayer> GetEnemies(Func<IDataModelArenaPlayer, bool> predicate = null);

	IReadOnlyList<IDataModelArenaPlayer> GetLeaderboards(Func<IDataModelArenaPlayer, bool> predicate = null);

	bool EqualsLeaderboards(IReadOnlyList<IDataModelArenaPlayer> leaderboards1, IReadOnlyList<IDataModelArenaPlayer> leaderboards2);

	NetworkGuildInfo GetGuildInfo(string playerId);

	IReadOnlyList<IDataModelArenaLog> GetLogs(Func<IDataModelArenaLog, bool> predicate = null);

	DateTime GetTimeRanking();

	UniTask<bool> Initialize(CancellationToken token);

	UniTask<bool> RequestCheckArenaDefense(CancellationToken token);

	UniTask<bool> RefreshArena(bool autoRefresh, bool refreshEnemies, DataRequestArenaBattleComplete requestArenaBattle, string refreshType, CancellationToken token);

	UniTask<bool> RefreshEnemies(CancellationToken cancellationToken);

	UniTask OnBattleBegan(CancellationToken token);

	int GetScore(bool isWin, int playerRating, int enemyRating, DataTypes.Leagues league);

	void OnEnemyPressBattle(IDataModelArenaPlayer arenaPlayer);

	UniTask OnEnemyPressLeaders(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, CancellationToken token);

	UniTask OnEnemyPressLog(IDataModelArenaPlayer arenaPlayer, bool attackDeck, IDataModelArenaLog log, NetworkGuildInfo guildInfo, CancellationToken token);

	UniTask OnBattleComplete(bool isWin, bool isLeave, bool haveDeadCards, int foilCards, bool isEnemyFirst, CancellationToken token);

	int GetUnclaimedLeagueRewardsCount();

	bool IsUnclaimedLeagueRewards();

	bool IsLeagueRewardUnclaimed(DataTypes.Leagues league);

	UniTask<LeagueReward> ClaimLeagueReward(DataTypes.Leagues league, bool isAutoClaim, CancellationToken token);

	bool IsWin(IDataModelArenaPlayer enemy);

	void ArenaRefill();

	IEnumerable<IDataModelMission> GetProgressMissions(DataTypes.Leagues league, bool isProgressLeague);

	bool IsUnclaimedMissionsRewards();

	UniTask<IReadOnlyList<IDataModelItem>> ClaimMissionsRewards(CancellationToken token);

	UniTask ClearNewDefenseLogCount(CancellationToken token);
}
