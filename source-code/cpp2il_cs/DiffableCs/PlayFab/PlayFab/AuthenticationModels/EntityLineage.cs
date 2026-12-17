namespace PlayFab.AuthenticationModels;

[Nullable(0)]
[NullableContext(1)]
public class EntityLineage : PlayFabBaseModel
{
	public string CharacterId; //Field offset: 0x10
	public string GroupId; //Field offset: 0x18
	public string MasterPlayerAccountId; //Field offset: 0x20
	public string NamespaceId; //Field offset: 0x28
	public string TitleId; //Field offset: 0x30
	public string TitlePlayerAccountId; //Field offset: 0x38

	public EntityLineage() { }

}

