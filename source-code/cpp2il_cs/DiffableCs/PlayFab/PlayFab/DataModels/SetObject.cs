namespace PlayFab.DataModels;

[Nullable(0)]
[NullableContext(1)]
public class SetObject : PlayFabBaseModel
{
	public object DataObject; //Field offset: 0x10
	public Nullable<Boolean> DeleteObject; //Field offset: 0x18
	public string EscapedDataObject; //Field offset: 0x20
	public string ObjectName; //Field offset: 0x28

	public SetObject() { }

}

