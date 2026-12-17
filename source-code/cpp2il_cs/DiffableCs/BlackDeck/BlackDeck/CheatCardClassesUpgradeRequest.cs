namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class CheatCardClassesUpgradeRequest : BaseRequest<CheatCardClassesUpgradeRequest, CheatCardClassesUpgradeResult>
{
	public CardClassType CardClass; //Field offset: 0x48
	public int Level; //Field offset: 0x4C

	public CheatCardClassesUpgradeRequest() { }

}

