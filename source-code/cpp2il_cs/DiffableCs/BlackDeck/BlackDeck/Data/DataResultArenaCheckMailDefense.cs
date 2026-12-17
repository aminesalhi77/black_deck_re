namespace BlackDeck.Data;

public sealed class DataResultArenaCheckMailDefense : BaseResult
{
	[Nullable(1)]
	public List<NetworkMail> ReadMails; //Field offset: 0x18
	public int NewDefenseLogCount; //Field offset: 0x20

	public DataResultArenaCheckMailDefense() { }

}

