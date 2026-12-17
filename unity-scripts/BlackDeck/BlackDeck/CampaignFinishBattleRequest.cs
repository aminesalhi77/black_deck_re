using System.Collections.Generic;

namespace BlackDeck;

public sealed class CampaignFinishBattleRequest : BaseRequest<CampaignFinishBattleRequest, CampaignFinishBattleResult>
{
	public int Difficulty;

	public int Level;

	public int Chapter;

	public int MinimumCardLevel;

	public bool HaveDeadCards;

	public bool AutoBattle;

	public int InstantBattlesCounter;

	public IReadOnlyList<int> AutoSellEquipmentsRanks;

	public bool IsWin;

	public int Stars;

	public int FoilCards;

	public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects;

	public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult;

	public string? TutorialStageId;
}
