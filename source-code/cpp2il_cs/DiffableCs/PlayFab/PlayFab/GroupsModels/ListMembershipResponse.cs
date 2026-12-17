namespace PlayFab.GroupsModels;

public class ListMembershipResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<GroupWithRoles> Groups; //Field offset: 0x20

	public ListMembershipResponse() { }

}

