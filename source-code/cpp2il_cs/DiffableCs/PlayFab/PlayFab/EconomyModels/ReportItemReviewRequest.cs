namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class ReportItemReviewRequest : PlayFabRequestCommon
{
	public CatalogAlternateId AlternateId; //Field offset: 0x18
	public Nullable<ConcernCategory> ConcernCategory; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public EntityKey Entity; //Field offset: 0x30
	public string ItemId; //Field offset: 0x38
	public string Reason; //Field offset: 0x40
	public string ReviewId; //Field offset: 0x48

	public ReportItemReviewRequest() { }

}

