namespace PlayFab.ProfilesModels;

[Nullable(0)]
[NullableContext(1)]
public class EntityDataObject : PlayFabBaseModel
{
	public object DataObject; //Field offset: 0x10
	public string EscapedDataObject; //Field offset: 0x18
	public string ObjectName; //Field offset: 0x20

	public EntityDataObject() { }

}

