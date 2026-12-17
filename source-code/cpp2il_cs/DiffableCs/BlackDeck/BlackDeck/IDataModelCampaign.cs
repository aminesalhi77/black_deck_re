namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelCampaign
{

	public int LastCampaignEpisodeEntered
	{
		 get { } //Length: 0
	}

	public int LastCampaignLevelEntered
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelProgressCampaign> Progress
	{
		 get { } //Length: 0
	}

	public int get_LastCampaignEpisodeEntered() { }

	public int get_LastCampaignLevelEntered() { }

	public IReadOnlyList<IDataModelProgressCampaign> get_Progress() { }

}

