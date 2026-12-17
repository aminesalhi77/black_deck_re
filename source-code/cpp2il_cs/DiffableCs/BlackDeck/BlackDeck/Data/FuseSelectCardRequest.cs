namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class FuseSelectCardRequest : BaseRequest<FuseSelectCardRequest, SelectCardRequestResult>
{
	public string FuseId; //Field offset: 0x48
	public int SlotIndex; //Field offset: 0x50
	public string FullCardId; //Field offset: 0x58

	[JsonConstructor]
	public FuseSelectCardRequest() { }

	public FuseSelectCardRequest(string fuseId, int slotIndex, string fullCardId) { }

}

