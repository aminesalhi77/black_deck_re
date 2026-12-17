using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventLiveOpsMissionClaim : IDataEventBase, IEventBase
{
	List<string> MissionIds { get; }
}
