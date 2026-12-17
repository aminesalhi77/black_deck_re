using System;

namespace BlackDeck;

public class FuseRefreshRequest : BaseRequest<FuseRefreshRequest, FuseRefreshResult>
{
	public DateTime Time;
}
