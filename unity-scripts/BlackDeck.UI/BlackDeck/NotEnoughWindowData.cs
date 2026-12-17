using BlackDeck.UI;

namespace BlackDeck;

public class NotEnoughWindowData : WindowData
{
	public NotEnoughWindows.NotEnoughWindowType WindowType { get; }

	public int ResourceNeeded { get; }

	public NotEnoughWindowData(NotEnoughWindows.NotEnoughWindowType windowType, int resourceNeeded = 1)
	{
	}
}
