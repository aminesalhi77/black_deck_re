namespace BlackDeck;

public sealed class CheatCompleteLevelsRequest : BaseRequest<CheatCompleteLevelsRequest, CheatCompleteLevelsResult>
{
	public int LevelsNumber;

	public int Difficulty;

	public int LastLevelInChapter;
}
