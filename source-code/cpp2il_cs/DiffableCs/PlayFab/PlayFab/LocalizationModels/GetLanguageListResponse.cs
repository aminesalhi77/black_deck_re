namespace PlayFab.LocalizationModels;

public class GetLanguageListResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<String> LanguageList; //Field offset: 0x20

	public GetLanguageListResponse() { }

}

