namespace PlayFab.ProfilesModels;

[Nullable(0)]
[NullableContext(1)]
public class SetProfileLanguageRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public Nullable<Int32> ExpectedVersion; //Field offset: 0x28
	public string Language; //Field offset: 0x30

	public SetProfileLanguageRequest() { }

}

