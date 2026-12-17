namespace PlayFab.GroupsModels;

public class UpdateGroupRoleResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public string OperationReason; //Field offset: 0x20
	public int ProfileVersion; //Field offset: 0x28
	public Nullable<OperationTypes> SetResult; //Field offset: 0x2C

	public UpdateGroupRoleResponse() { }

}

