namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class AutoGrindingBattleRequest : BaseRequest<AutoGrindingBattleRequest, AutoGrindingBattleResult>
{
	public GameMode GameMode; //Field offset: 0x48
	public int Price; //Field offset: 0x4C

	public AutoGrindingBattleRequest() { }

}

