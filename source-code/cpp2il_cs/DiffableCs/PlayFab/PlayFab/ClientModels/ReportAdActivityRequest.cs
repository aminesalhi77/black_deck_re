namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ReportAdActivityRequest : PlayFabRequestCommon
{
	public AdActivity Activity; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public string PlacementId; //Field offset: 0x28
	public string RewardId; //Field offset: 0x30

	public ReportAdActivityRequest() { }

}

