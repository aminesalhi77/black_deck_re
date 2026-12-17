namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class UnEquipCardAllRequest : BaseRequest<UnEquipCardAllRequest, UnEquipCardAllResult>
{
	public DeckType DeckType; //Field offset: 0x48
	public int DeckCount; //Field offset: 0x4C
	public string CardId; //Field offset: 0x50

	public UnEquipCardAllRequest() { }

}

