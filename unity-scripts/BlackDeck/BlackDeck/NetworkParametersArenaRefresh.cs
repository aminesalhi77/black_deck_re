using System;

namespace BlackDeck;

[Serializable]
public class NetworkParametersArenaRefresh : NetworkParametersBase
{
	public IDataModelArenaPlayer Profile;

	public IDataModelArenaPlayer BattleEnemy;

	public DataTypes.Leagues BattleEnemyLeague;

	public bool BattleIsWin;

	public int BattleCupsDelta;

	public bool RefreshEnemies;

	public int RankMinimum;

	public long TimeShift;

	public ParameterMatchmakingConfig MatchmakingConfig;

	public NetworkParametersArenaRefresh(IConfig config, IDataPlayer playerData, IDataModelArenaPlayer playerArena, bool refreshEnemies, DataRequestArenaBattleComplete dataRequest)
	{
	}
}
