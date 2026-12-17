namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class CampaignFinishBattleRequest : BaseRequest<CampaignFinishBattleRequest, CampaignFinishBattleResult>
{
	public int Difficulty; //Field offset: 0x48
	public int Level; //Field offset: 0x4C
	public int Chapter; //Field offset: 0x50
	public int MinimumCardLevel; //Field offset: 0x54
	public bool HaveDeadCards; //Field offset: 0x58
	public bool AutoBattle; //Field offset: 0x59
	public int InstantBattlesCounter; //Field offset: 0x5C
	public IReadOnlyList<Int32> AutoSellEquipmentsRanks; //Field offset: 0x60
	public bool IsWin; //Field offset: 0x68
	public int Stars; //Field offset: 0x6C
	public int FoilCards; //Field offset: 0x70
	public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects; //Field offset: 0x78
	public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult; //Field offset: 0x80
	[Nullable(2)]
	public string TutorialStageId; //Field offset: 0x88

	public CampaignFinishBattleRequest() { }

}

