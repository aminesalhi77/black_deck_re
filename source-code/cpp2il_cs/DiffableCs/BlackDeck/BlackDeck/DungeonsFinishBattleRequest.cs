namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DungeonsFinishBattleRequest : BaseRequest<DungeonsFinishBattleRequest, DungeonsFinishBattleResult>
{
	public bool AutoBattle; //Field offset: 0x48
	public bool AutoGrinding; //Field offset: 0x49
	public string DungeonID; //Field offset: 0x50
	public int DungeonLevel; //Field offset: 0x58
	public bool IsWin; //Field offset: 0x5C
	public bool HaveDeadCards; //Field offset: 0x5D
	public int FoilCards; //Field offset: 0x60
	public int InstantBattlesCounter; //Field offset: 0x64
	public IReadOnlyList<Int32> AutoSellEquipmentsRanks; //Field offset: 0x68
	public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects; //Field offset: 0x70
	public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult; //Field offset: 0x78
	public IReadOnlyList<IDeckCard> TargetDeckCards; //Field offset: 0x80

	public DungeonsFinishBattleRequest() { }

}

