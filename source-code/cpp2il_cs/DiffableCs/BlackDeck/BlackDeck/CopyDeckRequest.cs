namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CopyDeckRequest : BaseRequest<CopyDeckRequest, CopyDeckRequestResult>
{
	public string SourceDeck; //Field offset: 0x48
	public string TargetDeck; //Field offset: 0x50

	public CopyDeckRequest() { }

}

