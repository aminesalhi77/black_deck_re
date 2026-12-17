namespace BlackDeck;

public sealed class UpdateProfileRequest : BaseRequest<UpdateProfileRequest, UpdateProfileResult>
{
	public readonly bool IsMissionTrigger;

	public readonly int TechGroup;

	public readonly string UserCountry;

	public readonly int IsBetaTest;

	public readonly BackendType BackendType;

	public readonly bool IsFoilMigration1295;

	public UpdateProfileRequest(bool isMissionTrigger, int techGroup, string userCountry, int isBetaTest, BackendType backendType, bool isFoilMigration1295)
	{
	}
}
