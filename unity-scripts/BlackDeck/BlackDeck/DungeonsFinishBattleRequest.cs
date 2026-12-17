using System.Collections.Generic;

namespace BlackDeck;

public sealed class DungeonsFinishBattleRequest : BaseRequest<DungeonsFinishBattleRequest, DungeonsFinishBattleResult>
{
	public bool AutoBattle;

	public bool AutoGrinding;

	public string DungeonID;

	public int DungeonLevel;

	public bool IsWin;

	public bool HaveDeadCards;

	public int FoilCards;

	public int InstantBattlesCounter;

	public IReadOnlyList<int> AutoSellEquipmentsRanks;

	public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects;

	public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult;

	public IReadOnlyList<IDeckCard> TargetDeckCards;
}
