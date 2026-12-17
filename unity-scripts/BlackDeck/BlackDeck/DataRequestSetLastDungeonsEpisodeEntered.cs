namespace BlackDeck;

public class DataRequestSetLastDungeonsEpisodeEntered : BaseRequest<DataRequestSetLastDungeonsEpisodeEntered, DataResultSetLastDungeonsEpisodeEntered>
{
	public int Episode;

	public DataRequestSetLastDungeonsEpisodeEntered(int episode)
	{
	}
}
