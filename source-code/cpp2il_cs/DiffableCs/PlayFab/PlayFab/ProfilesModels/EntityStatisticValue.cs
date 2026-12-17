namespace PlayFab.ProfilesModels;

[Nullable(0)]
[NullableContext(1)]
public class EntityStatisticValue : PlayFabBaseModel
{
	public Dictionary<String, EntityStatisticChildValue> ChildStatistics; //Field offset: 0x10
	public string Metadata; //Field offset: 0x18
	public string Name; //Field offset: 0x20
	public Nullable<Int32> Value; //Field offset: 0x28
	public int Version; //Field offset: 0x30

	public EntityStatisticValue() { }

}

