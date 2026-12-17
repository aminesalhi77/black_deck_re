namespace BlackDeck;

[NullableContext(1)]
public interface ICampaignStages
{

	public IReadOnlyList<IConfigCampaignStage> GetStages
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCampaignStage> get_GetStages() { }

}

