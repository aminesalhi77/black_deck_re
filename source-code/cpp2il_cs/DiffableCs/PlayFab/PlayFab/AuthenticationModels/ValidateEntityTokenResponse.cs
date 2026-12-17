namespace PlayFab.AuthenticationModels;

[Nullable(0)]
[NullableContext(1)]
public class ValidateEntityTokenResponse : PlayFabResultCommon
{
	public EntityKey Entity; //Field offset: 0x20
	public Nullable<IdentifiedDeviceType> IdentifiedDeviceType; //Field offset: 0x28
	public Nullable<LoginIdentityProvider> IdentityProvider; //Field offset: 0x30
	public string IdentityProviderIssuedId; //Field offset: 0x38
	public EntityLineage Lineage; //Field offset: 0x40

	public ValidateEntityTokenResponse() { }

}

