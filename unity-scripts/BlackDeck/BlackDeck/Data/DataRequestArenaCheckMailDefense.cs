using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataRequestArenaCheckMailDefense : BaseRequest<DataRequestArenaCheckMailDefense, DataResultArenaCheckMailDefense>
{
	public List<NetworkMail> Mails;
}
