namespace PlayFab.ClientModels;

public class CatalogItemConsumableInfo : PlayFabBaseModel
{
	public Nullable<UInt32> UsageCount; //Field offset: 0x10
	public Nullable<UInt32> UsagePeriod; //Field offset: 0x18
	[Nullable(1)]
	public string UsagePeriodGroup; //Field offset: 0x20

	public CatalogItemConsumableInfo() { }

}

