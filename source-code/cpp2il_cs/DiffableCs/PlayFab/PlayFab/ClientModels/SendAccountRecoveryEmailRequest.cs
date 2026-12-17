namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class SendAccountRecoveryEmailRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string Email; //Field offset: 0x20
	public string EmailTemplateId; //Field offset: 0x28
	public string TitleId; //Field offset: 0x30

	public SendAccountRecoveryEmailRequest() { }

}

