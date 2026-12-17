namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class TowerFinishBattleRequest : BaseRequest<TowerFinishBattleRequest, TowerFinishBattleResult>
{
	public ITowerCheckpointProgress Progress; //Field offset: 0x48
	public int Checkpoint; //Field offset: 0x50
	public int MaxProgress; //Field offset: 0x54
	public int MaxFloor; //Field offset: 0x58
	public int LastProgress; //Field offset: 0x5C
	public int FoilCards; //Field offset: 0x60
	public bool IsWin; //Field offset: 0x64
	public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects; //Field offset: 0x68
	public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult; //Field offset: 0x70

	public TowerFinishBattleRequest() { }

}

