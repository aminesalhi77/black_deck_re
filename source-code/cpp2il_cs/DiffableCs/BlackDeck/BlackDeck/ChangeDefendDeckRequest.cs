namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class ChangeDefendDeckRequest : BaseRequest<ChangeDefendDeckRequest, ChangeDefendDeckRequestResult>
{
	[Nullable(2)]
	public string LeaderCardId; //Field offset: 0x48
	public IReadOnlyList<String> CardIds; //Field offset: 0x50
	public int DeckIndex; //Field offset: 0x58

	public ChangeDefendDeckRequest() { }

}

