namespace BlackDeck.UI;

public class WarningErrorWindowData : WindowData
{
	public string Key { get; }

	public bool CloseEverywhere { get; }

	public string MailKey { get; }

	public string MailValue { get; }

	public bool IsCreateNewAccount { get; }

	public WarningErrorWindowData(string key, bool closeEverywhere = false, string mailKey = "", string mailValue = "", bool isCreateNewAccount = false)
	{
	}
}
