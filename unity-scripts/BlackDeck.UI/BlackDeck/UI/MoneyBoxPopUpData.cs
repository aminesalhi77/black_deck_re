namespace BlackDeck.UI;

public class MoneyBoxPopUpData : WindowData
{
	public IWidget Widget { get; }

	public MoneyBoxProgressData ProgressData { get; }

	public MoneyBoxPopUpData(MoneyBoxProgressData progressData, IWidget widget)
	{
	}
}
