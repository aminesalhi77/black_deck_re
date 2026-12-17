namespace PlayFab.GroupsModels;

[Nullable(0)]
[NullableContext(1)]
public class ListGroupBlocksRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Group; //Field offset: 0x20

	public ListGroupBlocksRequest() { }

}

