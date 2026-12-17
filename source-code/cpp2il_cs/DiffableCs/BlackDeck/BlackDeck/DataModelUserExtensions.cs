namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class DataModelUserExtensions
{

	[Extension]
	public static TimeSpan GetOnlineTimeAgo(IDataModelArenaPlayer dataModel) { }

	[Extension]
	public static bool IsPlayerOnline(IDataModelArenaPlayer dataModel) { }

	[Extension]
	public static bool IsPlayerOnline(NetworkUserInfo dataModel) { }

	private static bool IsPlayerOnline(long timeServer, long lastSyncTime) { }

}

