namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(2)]
public sealed class ValidateProfileRequest : BaseRequest<ValidateProfileRequest, ValidateProfileResult>
{
	public bool IsCreated; //Field offset: 0x48
	public Version VersionMigrate; //Field offset: 0x50

	public ValidateProfileRequest(bool isCreated, Version versionMigrate) { }

}

