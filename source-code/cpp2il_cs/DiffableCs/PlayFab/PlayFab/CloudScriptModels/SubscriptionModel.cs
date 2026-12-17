namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class SubscriptionModel : PlayFabBaseModel
{
	public DateTime Expiration; //Field offset: 0x10
	public DateTime InitialSubscriptionTime; //Field offset: 0x18
	public bool IsActive; //Field offset: 0x20
	public Nullable<SubscriptionProviderStatus> Status; //Field offset: 0x24
	public string SubscriptionId; //Field offset: 0x30
	public string SubscriptionItemId; //Field offset: 0x38
	public string SubscriptionProvider; //Field offset: 0x40

	public SubscriptionModel() { }

}

