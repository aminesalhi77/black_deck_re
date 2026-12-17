namespace BlackDeck;

public class DataRequestSetLastCampaignLevelEntered : BaseRequest<DataRequestSetLastCampaignLevelEntered, DataResultSetLastCampaignLevelEntered>
{
	public int Level;

	public DataRequestSetLastCampaignLevelEntered(int level)
	{
	}
}
