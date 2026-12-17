namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class FuseCardRemoveRequest : BaseRequest<FuseCardRemoveRequest, FuseCardRemoveRequestResult>
{
	public List<String> CardIds; //Field offset: 0x48

	[JsonConstructor]
	public FuseCardRemoveRequest() { }

	public FuseCardRemoveRequest(List<String> cardIds) { }

}

