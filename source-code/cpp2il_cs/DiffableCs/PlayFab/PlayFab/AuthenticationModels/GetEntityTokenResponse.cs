namespace PlayFab.AuthenticationModels;

[Nullable(0)]
[NullableContext(1)]
public class GetEntityTokenResponse : PlayFabResultCommon
{
	public EntityKey Entity; //Field offset: 0x20
	public string EntityToken; //Field offset: 0x28
	public Nullable<DateTime> TokenExpiration; //Field offset: 0x30

	public GetEntityTokenResponse() { }

}

