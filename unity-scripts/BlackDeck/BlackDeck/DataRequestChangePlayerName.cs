namespace BlackDeck;

public class DataRequestChangePlayerName : BaseRequest<DataRequestChangePlayerName, DataResultChangePlayerName>
{
	public string Name;

	public bool Initialize;
}
