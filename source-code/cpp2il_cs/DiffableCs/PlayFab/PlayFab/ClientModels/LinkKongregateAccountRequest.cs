namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkKongregateAccountRequest : PlayFabRequestCommon
{
	public string AuthTicket; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public Nullable<Boolean> ForceLink; //Field offset: 0x28
	public string KongregateId; //Field offset: 0x30

	public LinkKongregateAccountRequest() { }

}

