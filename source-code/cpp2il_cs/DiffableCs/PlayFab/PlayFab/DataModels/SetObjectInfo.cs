namespace PlayFab.DataModels;

[Nullable(0)]
[NullableContext(1)]
public class SetObjectInfo : PlayFabBaseModel
{
	public string ObjectName; //Field offset: 0x10
	public string OperationReason; //Field offset: 0x18
	public Nullable<OperationTypes> SetResult; //Field offset: 0x20

	public SetObjectInfo() { }

}

