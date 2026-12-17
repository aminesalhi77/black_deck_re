using System.Collections.Generic;

namespace Nakama;

public interface IChannel
{
	string Id { get; }

	IEnumerable<IUserPresence> Presences { get; }
}
