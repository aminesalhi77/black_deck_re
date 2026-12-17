namespace PlayFab.ProfilesModels;

[Nullable(0)]
[NullableContext(1)]
public class EntityStatisticChildValue : PlayFabBaseModel
{
	public string ChildName; //Field offset: 0x10
	public string Metadata; //Field offset: 0x18
	public int Value; //Field offset: 0x20

	public EntityStatisticChildValue() { }

}

