namespace PlayFab.ClientModels;

public class GetCharacterStatisticsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public Dictionary<String, Int32> CharacterStatistics; //Field offset: 0x20

	public GetCharacterStatisticsResult() { }

}

