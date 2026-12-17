using Newtonsoft.Json;

namespace BlackDeck;

public class DataRequestGuildFragmentsSend : BaseRequest<DataRequestGuildFragmentsSend, DataResultGuildFragmentsSend>
{
	public string CardId;

	public int Count;

	public int ChapterIndex;

	public string HelpId;

	[JsonConstructor]
	public DataRequestGuildFragmentsSend()
	{
	}

	public DataRequestGuildFragmentsSend(string cardId, int count, int chapterIndex, string helpId)
	{
	}
}
