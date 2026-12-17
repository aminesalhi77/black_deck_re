namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class CheatAddCardsRequest : BaseRequest<CheatAddCardsRequest, CheatAddCardsResult>
{
	public List<String> Ids; //Field offset: 0x48
	public int Level; //Field offset: 0x50
	public int Stars; //Field offset: 0x54
	public int Ascend; //Field offset: 0x58
	public int FoilLevel; //Field offset: 0x5C
	public int TraitLevel; //Field offset: 0x60

	public CheatAddCardsRequest() { }

}

