namespace BlackDeck.UI;

public class SummonWindowData : WindowData
{
	public SummonChip3dWindow SummonChip3dWindow { get; }

	public int TabIndex { get; }

	public string Tab { get; }

	public SummonWindowData(SummonChip3dWindow summonChip3dWindow, int tabIndex, string tab = "")
	{
	}
}
