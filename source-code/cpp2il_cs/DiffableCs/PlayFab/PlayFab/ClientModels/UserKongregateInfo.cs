namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UserKongregateInfo : PlayFabBaseModel
{
	public string KongregateId; //Field offset: 0x10
	public string KongregateName; //Field offset: 0x18

	public UserKongregateInfo() { }

}

