namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersArenaRefresh : NetworkParametersBase
{
	public IDataModelArenaPlayer Profile; //Field offset: 0x88
	public IDataModelArenaPlayer BattleEnemy; //Field offset: 0x90
	public Leagues BattleEnemyLeague; //Field offset: 0x98
	public bool BattleIsWin; //Field offset: 0x9C
	public int BattleCupsDelta; //Field offset: 0xA0
	public bool RefreshEnemies; //Field offset: 0xA4
	public int RankMinimum; //Field offset: 0xA8
	public long TimeShift; //Field offset: 0xB0
	public ParameterMatchmakingConfig MatchmakingConfig; //Field offset: 0xB8

	public NetworkParametersArenaRefresh(IConfig config, IDataPlayer playerData, IDataModelArenaPlayer playerArena, bool refreshEnemies, DataRequestArenaBattleComplete dataRequest) { }

}

