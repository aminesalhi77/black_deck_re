namespace BlackDeck;

public interface IDataModelInfo
{

	public bool IsShowArenaAlertFreeRefresh
	{
		 get { } //Length: 0
	}

	public int RateStatus
	{
		 get { } //Length: 0
	}

	public bool get_IsShowArenaAlertFreeRefresh() { }

	public int get_RateStatus() { }

	public int GetAlertCounter(AlertType alertType) { }

}

