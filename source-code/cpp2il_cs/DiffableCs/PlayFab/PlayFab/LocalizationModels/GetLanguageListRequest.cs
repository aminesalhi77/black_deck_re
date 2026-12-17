namespace PlayFab.LocalizationModels;

public class GetLanguageListRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public GetLanguageListRequest() { }

}

