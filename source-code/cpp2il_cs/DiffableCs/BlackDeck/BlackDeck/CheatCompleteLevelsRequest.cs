namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class CheatCompleteLevelsRequest : BaseRequest<CheatCompleteLevelsRequest, CheatCompleteLevelsResult>
{
	public int LevelsNumber; //Field offset: 0x48
	public int Difficulty; //Field offset: 0x4C
	public int LastLevelInChapter; //Field offset: 0x50

	public CheatCompleteLevelsRequest() { }

}

