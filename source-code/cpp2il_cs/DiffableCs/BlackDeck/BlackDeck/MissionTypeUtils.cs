namespace BlackDeck;

[Extension]
public static class MissionTypeUtils
{

	[NullableContext(1)]
	public static MissionType FromString(string type) { }

	[Extension]
	public static bool IsChallenge(MissionType type) { }

	[Extension]
	public static bool IsEvent(MissionType type) { }

	[Extension]
	public static bool IsGuildQuest(MissionType type) { }

	[Extension]
	public static bool IsMission(MissionType type) { }

	[Extension]
	public static bool IsProgress(MissionType type) { }

	[Extension]
	public static bool IsQuest(MissionType type) { }

}

