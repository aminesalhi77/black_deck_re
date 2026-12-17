namespace BlackDeck.UI;

public class AutoGrindingResultWindowData : WindowData
{
	public IConfigDungeonChapter? Chapter { get; private set; }

	public AutoGrindingResultWindowData(IConfigDungeonChapter? chapter = null)
	{
	}
}
