namespace PlayFab.GroupsModels;

public class ListGroupInvitationsResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<GroupInvitation> Invitations; //Field offset: 0x20

	public ListGroupInvitationsResponse() { }

}

