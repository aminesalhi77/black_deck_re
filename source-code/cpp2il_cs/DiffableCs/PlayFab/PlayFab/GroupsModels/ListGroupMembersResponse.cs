namespace PlayFab.GroupsModels;

public class ListGroupMembersResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<EntityMemberRole> Members; //Field offset: 0x20

	public ListGroupMembersResponse() { }

}

