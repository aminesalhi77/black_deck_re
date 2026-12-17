namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UserTitleInfo : PlayFabBaseModel
{
	public string AvatarUrl; //Field offset: 0x10
	public DateTime Created; //Field offset: 0x18
	public string DisplayName; //Field offset: 0x20
	public Nullable<DateTime> FirstLogin; //Field offset: 0x28
	public Nullable<Boolean> isBanned; //Field offset: 0x38
	public Nullable<DateTime> LastLogin; //Field offset: 0x40
	public Nullable<UserOrigination> Origination; //Field offset: 0x50
	public EntityKey TitlePlayerAccount; //Field offset: 0x58

	public UserTitleInfo() { }

}

