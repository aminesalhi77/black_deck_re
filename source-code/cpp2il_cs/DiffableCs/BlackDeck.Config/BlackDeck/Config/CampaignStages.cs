namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class CampaignStages : ICampaignStages
{
	[SerializeField]
	private List<CampaignStage> stages; //Field offset: 0x10

	public override IReadOnlyList<IConfigCampaignStage> GetStages
	{
		 get { } //Length: 8
	}

	public CampaignStages(List<CampaignStage> stages) { }

	public override IReadOnlyList<IConfigCampaignStage> get_GetStages() { }

}

