namespace PlayFab.ProfilesModels;

[Nullable(0)]
[NullableContext(1)]
public class EntityPermissionStatement : PlayFabBaseModel
{
	public string Action; //Field offset: 0x10
	public string Comment; //Field offset: 0x18
	public object Condition; //Field offset: 0x20
	public EffectType Effect; //Field offset: 0x28
	public object Principal; //Field offset: 0x30
	public string Resource; //Field offset: 0x38

	public EntityPermissionStatement() { }

}

