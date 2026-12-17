namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class MembershipModel : PlayFabBaseModel
{
	public bool IsActive; //Field offset: 0x10
	public DateTime MembershipExpiration; //Field offset: 0x18
	public string MembershipId; //Field offset: 0x20
	public Nullable<DateTime> OverrideExpiration; //Field offset: 0x28
	public List<SubscriptionModel> Subscriptions; //Field offset: 0x38

	public MembershipModel() { }

}

