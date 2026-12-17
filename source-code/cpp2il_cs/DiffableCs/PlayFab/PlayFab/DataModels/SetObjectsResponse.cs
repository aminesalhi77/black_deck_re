namespace PlayFab.DataModels;

public class SetObjectsResponse : PlayFabResultCommon
{
	public int ProfileVersion; //Field offset: 0x20
	[Nullable(1)]
	public List<SetObjectInfo> SetResults; //Field offset: 0x28

	public SetObjectsResponse() { }

}

