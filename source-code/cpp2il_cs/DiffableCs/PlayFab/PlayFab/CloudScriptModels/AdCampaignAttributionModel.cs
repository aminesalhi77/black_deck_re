namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class AdCampaignAttributionModel : PlayFabBaseModel
{
	public DateTime AttributedAt; //Field offset: 0x10
	public string CampaignId; //Field offset: 0x18
	public string Platform; //Field offset: 0x20

	public AdCampaignAttributionModel() { }

}

