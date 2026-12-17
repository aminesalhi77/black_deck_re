namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UpdateCharacterStatisticsRequest : PlayFabRequestCommon
{
	public string CharacterId; //Field offset: 0x18
	public Dictionary<String, Int32> CharacterStatistics; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28

	public UpdateCharacterStatisticsRequest() { }

}

