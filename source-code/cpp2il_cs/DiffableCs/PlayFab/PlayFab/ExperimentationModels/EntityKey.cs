namespace PlayFab.ExperimentationModels;

[Nullable(0)]
[NullableContext(1)]
public class EntityKey : PlayFabBaseModel
{
	public string Id; //Field offset: 0x10
	public string Type; //Field offset: 0x18

	public EntityKey() { }

}

