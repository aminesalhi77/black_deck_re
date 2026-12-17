namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class DataTypesUtils
{

	[Extension]
	public static bool CanBeChangedLocallyAndRemoteAtTheSameTime(string data) { }

	[Extension]
	public static bool CanBeUpdatedFromRemoteAfterGameStart(string data) { }

	[Extension]
	public static bool IsLegacy(GroupData data) { }

	[Extension]
	public static bool IsLegacyForVersion(GroupData data, Version version) { }

}

