namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class CatalogAlternateId : PlayFabBaseModel
{
	public string Type; //Field offset: 0x10
	public string Value; //Field offset: 0x18

	public CatalogAlternateId() { }

}

