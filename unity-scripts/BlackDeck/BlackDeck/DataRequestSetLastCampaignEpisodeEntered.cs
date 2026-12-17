namespace BlackDeck;

public class DataRequestSetLastCampaignEpisodeEntered : BaseRequest<DataRequestSetLastCampaignEpisodeEntered, DataResultSetLastCampaignEpisodeEntered>
{
	public int Episode;

	public DataRequestSetLastCampaignEpisodeEntered(int episode)
	{
	}
}
