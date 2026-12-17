namespace BlackDeck;

public sealed class DataRequestDungeonDisableAlert : BaseRequest<DataRequestDungeonDisableAlert, DataResultDungeonDisableAlert>
{
	public bool IsAllFactions { get; private set; }

	public DataRequestDungeonDisableAlert(bool isAllFactions)
	{
	}
}
