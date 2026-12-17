namespace PlayFab.DataModels;

[Nullable(0)]
[NullableContext(1)]
public class InitiateFileUploadsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public List<String> FileNames; //Field offset: 0x28
	public Nullable<Int32> ProfileVersion; //Field offset: 0x30

	public InitiateFileUploadsRequest() { }

}

