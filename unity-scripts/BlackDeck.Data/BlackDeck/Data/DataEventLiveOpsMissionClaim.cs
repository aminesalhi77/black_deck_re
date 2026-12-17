using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataEventLiveOpsMissionClaim : IDataEventLiveOpsMissionClaim, IDataEventBase, IEventBase
{
	public List<string> MissionIds { get; }

	public DataEventLiveOpsMissionClaim(List<string> ids)
	{
	}
}
