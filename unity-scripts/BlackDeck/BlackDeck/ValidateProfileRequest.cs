using System;

namespace BlackDeck;

public sealed class ValidateProfileRequest : BaseRequest<ValidateProfileRequest, ValidateProfileResult>
{
	public bool IsCreated;

	public Version? VersionMigrate;

	public ValidateProfileRequest(bool isCreated, Version? versionMigrate)
	{
	}
}
