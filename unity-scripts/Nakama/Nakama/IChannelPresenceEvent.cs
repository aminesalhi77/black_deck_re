using System.Collections.Generic;

namespace Nakama;

public interface IChannelPresenceEvent
{
	IEnumerable<IUserPresence> Joins { get; }

	IEnumerable<IUserPresence> Leaves { get; }
}
