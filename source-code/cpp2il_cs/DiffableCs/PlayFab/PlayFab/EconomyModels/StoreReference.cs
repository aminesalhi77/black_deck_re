namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class StoreReference : PlayFabBaseModel
{
	public CatalogAlternateId AlternateId; //Field offset: 0x10
	public string Id; //Field offset: 0x18

	public StoreReference() { }

}

