namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class UpdateProfileRequest : BaseRequest<UpdateProfileRequest, UpdateProfileResult>
{
	public readonly bool IsMissionTrigger; //Field offset: 0x48
	public readonly int TechGroup; //Field offset: 0x4C
	public readonly string UserCountry; //Field offset: 0x50
	public readonly int IsBetaTest; //Field offset: 0x58
	public readonly BackendType BackendType; //Field offset: 0x5C
	public readonly bool IsFoilMigration1295; //Field offset: 0x60

	public UpdateProfileRequest(bool isMissionTrigger, int techGroup, string userCountry, int isBetaTest, BackendType backendType, bool isFoilMigration1295) { }

}

