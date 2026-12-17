namespace BlackDeck;

public interface IDataModelInfo
{
	int RateStatus { get; }

	bool IsShowArenaAlertFreeRefresh { get; }

	int GetAlertCounter(AlertType alertType);
}
