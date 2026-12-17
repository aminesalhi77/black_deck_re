using System;

namespace BlackDeck;

public static class DataTypesUtils
{
	public static bool IsLegacy(this DataTypes.GroupData data)
	{
		return false;
	}

	public static bool IsLegacyForVersion(this DataTypes.GroupData data, Version version)
	{
		return false;
	}

	public static bool CanBeUpdatedFromRemoteAfterGameStart(this string data)
	{
		return false;
	}

	public static bool CanBeChangedLocallyAndRemoteAtTheSameTime(this string data)
	{
		return false;
	}
}
