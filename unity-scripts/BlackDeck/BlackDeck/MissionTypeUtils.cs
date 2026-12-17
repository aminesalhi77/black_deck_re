namespace BlackDeck;

public static class MissionTypeUtils
{
	public static DataTypes.MissionType FromString(string type)
	{
		return DataTypes.MissionType.Unknown;
	}

	public static bool IsQuest(this DataTypes.MissionType type)
	{
		return false;
	}

	public static bool IsChallenge(this DataTypes.MissionType type)
	{
		return false;
	}

	public static bool IsEvent(this DataTypes.MissionType type)
	{
		return false;
	}

	public static bool IsMission(this DataTypes.MissionType type)
	{
		return false;
	}

	public static bool IsProgress(this DataTypes.MissionType type)
	{
		return false;
	}

	public static bool IsGuildQuest(this DataTypes.MissionType type)
	{
		return false;
	}
}
