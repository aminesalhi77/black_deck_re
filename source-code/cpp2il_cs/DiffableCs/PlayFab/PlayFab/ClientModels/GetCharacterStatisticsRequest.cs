namespace PlayFab.ClientModels;

public class GetCharacterStatisticsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public string CharacterId; //Field offset: 0x18

	public GetCharacterStatisticsRequest() { }

}

