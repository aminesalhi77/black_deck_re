namespace PlayFab.ClientModels;

public class GetTitleNewsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<TitleNewsItem> News; //Field offset: 0x20

	public GetTitleNewsResult() { }

}

