namespace PlayFab.GroupsModels;

public class ListGroupApplicationsResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<GroupApplication> Applications; //Field offset: 0x20

	public ListGroupApplicationsResponse() { }

}

