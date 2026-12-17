using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataRequestArenaBattleComplete : BaseRequest<DataRequestArenaBattleComplete, DataResultArenaBattleComplete>
{
	public IDataModelArenaPlayer Enemy;

	public bool HaveDeadCards;

	public bool IsWin;

	public int FoilCards;

	public int CupsDelta;

	public DataTypes.Leagues EnemyLeague;

	public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects;

	public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult;
}
