namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CheatAddGodsShardsRequest : BaseRequest<CheatAddGodsShardsRequest, CheatAddGodsShardsResult>
{
	public List<String> CardsIds; //Field offset: 0x48
	public int Level; //Field offset: 0x50
	public int Rank; //Field offset: 0x54
	public int Count; //Field offset: 0x58

	[JsonConstructor]
	public CheatAddGodsShardsRequest() { }

	public CheatAddGodsShardsRequest(List<String> cardsIds, int count, int level, int rank) { }

}

