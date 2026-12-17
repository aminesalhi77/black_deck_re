namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DungeonsStartBattleRequest : BaseRequest<DungeonsStartBattleRequest, DungeonsStartBattleResult>
{
	public string DungeonID; //Field offset: 0x48
	public int DungeonLevel; //Field offset: 0x50

	public DungeonsStartBattleRequest() { }

}

