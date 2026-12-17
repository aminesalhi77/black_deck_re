namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class PartialLoadProfileRequest : BaseRequest<PartialLoadProfileRequest, PartialLoadProfileResult>
{
	public Dictionary<String, String> PartialRemoteData; //Field offset: 0x48

	public virtual bool IsForced
	{
		 get { } //Length: 8
	}

	public PartialLoadProfileRequest() { }

	public virtual bool get_IsForced() { }

}

