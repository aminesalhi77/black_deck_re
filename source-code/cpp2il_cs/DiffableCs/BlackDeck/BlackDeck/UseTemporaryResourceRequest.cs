namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class UseTemporaryResourceRequest : BaseRequest<UseTemporaryResourceRequest, UseTemporaryResourceResult>
{
	public DateTime TimeNow; //Field offset: 0x48
	public ResourceType Type; //Field offset: 0x50
	public int Amount; //Field offset: 0x54

	public UseTemporaryResourceRequest() { }

}

