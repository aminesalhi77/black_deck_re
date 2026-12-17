namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestGuildFragmentsSend : BaseRequest<DataRequestGuildFragmentsSend, DataResultGuildFragmentsSend>
{
	public string CardId; //Field offset: 0x48
	public int Count; //Field offset: 0x50
	public int ChapterIndex; //Field offset: 0x54
	public string HelpId; //Field offset: 0x58

	[JsonConstructor]
	public DataRequestGuildFragmentsSend() { }

	public DataRequestGuildFragmentsSend(string cardId, int count, int chapterIndex, string helpId) { }

}

