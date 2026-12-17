namespace BlackDeck;

public class DataRequestSetLastDungeonsLevelEntered : BaseRequest<DataRequestSetLastDungeonsLevelEntered, DataResultSetLastDungeonsLevelEntered>
{
	public int Level;

	public DataRequestSetLastDungeonsLevelEntered(int level)
	{
	}
}
