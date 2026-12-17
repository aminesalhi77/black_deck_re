namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestArenaBattleComplete : BaseRequest<DataRequestArenaBattleComplete, DataResultArenaBattleComplete>
{
	public IDataModelArenaPlayer Enemy; //Field offset: 0x48
	public bool HaveDeadCards; //Field offset: 0x50
	public bool IsWin; //Field offset: 0x51
	public int FoilCards; //Field offset: 0x54
	public int CupsDelta; //Field offset: 0x58
	public Leagues EnemyLeague; //Field offset: 0x5C
	public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects; //Field offset: 0x60
	public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult; //Field offset: 0x68

	public DataRequestArenaBattleComplete() { }

}

