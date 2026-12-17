namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class FuseCardRequest : BaseRequest<FuseCardRequest, FuseCardRequestResult>
{
	public string FuseId; //Field offset: 0x48

	[JsonConstructor]
	public FuseCardRequest() { }

	public FuseCardRequest(string fuseId) { }

}

