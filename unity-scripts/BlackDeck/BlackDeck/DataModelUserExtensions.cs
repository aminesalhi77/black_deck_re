using System;

namespace BlackDeck;

public static class DataModelUserExtensions
{
	public static bool IsPlayerOnline(this IDataModelArenaPlayer dataModel)
	{
		return false;
	}

	public static bool IsPlayerOnline(this NetworkUserInfo dataModel)
	{
		return false;
	}

	private static bool IsPlayerOnline(long timeServer, long lastSyncTime)
	{
		return false;
	}

	public static TimeSpan GetOnlineTimeAgo(this IDataModelArenaPlayer dataModel)
	{
		return default;
	}
}
