namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CheatAddLootRequest : BaseRequest<CheatAddLootRequest, CheatAddLootResult>
{
	public int Limit; //Field offset: 0x48
	public LootMode Mode; //Field offset: 0x4C
	public string A; //Field offset: 0x50
	public int B; //Field offset: 0x58
	public int C; //Field offset: 0x5C

	public CheatAddLootRequest() { }

}

