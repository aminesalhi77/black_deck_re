namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class CollectionFilter : PlayFabBaseModel
{
	public List<Container_Dictionary_String_String> Excludes; //Field offset: 0x10
	public List<Container_Dictionary_String_String> Includes; //Field offset: 0x18

	public CollectionFilter() { }

}

