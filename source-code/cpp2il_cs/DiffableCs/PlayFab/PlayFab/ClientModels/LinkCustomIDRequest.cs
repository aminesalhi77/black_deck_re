namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class LinkCustomIDRequest : PlayFabRequestCommon
{
	public string CustomId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public Nullable<Boolean> ForceLink; //Field offset: 0x28

	public LinkCustomIDRequest() { }

}

