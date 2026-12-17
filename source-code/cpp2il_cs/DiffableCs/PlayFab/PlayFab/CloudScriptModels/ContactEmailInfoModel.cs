namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class ContactEmailInfoModel : PlayFabBaseModel
{
	public string EmailAddress; //Field offset: 0x10
	public string Name; //Field offset: 0x18
	public Nullable<EmailVerificationStatus> VerificationStatus; //Field offset: 0x20

	public ContactEmailInfoModel() { }

}

