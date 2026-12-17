using System.Collections.Generic;

namespace BlackDeck;

public sealed class TowerFinishBattleRequest : BaseRequest<TowerFinishBattleRequest, TowerFinishBattleResult>
{
	public ITowerCheckpointProgress Progress;

	public int Checkpoint;

	public int MaxProgress;

	public int MaxFloor;

	public int LastProgress;

	public int FoilCards;

	public bool IsWin;

	public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects;

	public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult;
}
