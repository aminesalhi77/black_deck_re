namespace PlayFab.AuthenticationModels;

[Nullable(0)]
[NullableContext(1)]
public class EntityTokenResponse : PlayFabBaseModel
{
	public EntityKey Entity; //Field offset: 0x10
	public string EntityToken; //Field offset: 0x18
	public Nullable<DateTime> TokenExpiration; //Field offset: 0x20

	public EntityTokenResponse() { }

}

