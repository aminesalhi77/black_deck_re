using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataResultArenaCheckMailDefense : BaseResult
{
	public List<NetworkMail> ReadMails;

	public int NewDefenseLogCount;
}
