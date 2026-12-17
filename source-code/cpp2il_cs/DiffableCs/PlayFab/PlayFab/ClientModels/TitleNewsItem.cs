namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class TitleNewsItem : PlayFabBaseModel
{
	public string Body; //Field offset: 0x10
	public string NewsId; //Field offset: 0x18
	public DateTime Timestamp; //Field offset: 0x20
	public string Title; //Field offset: 0x28

	public TitleNewsItem() { }

}

