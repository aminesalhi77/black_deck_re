namespace PlayFab.GroupsModels;

public class ListGroupBlocksResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<GroupBlock> BlockedEntities; //Field offset: 0x20

	public ListGroupBlocksResponse() { }

}

