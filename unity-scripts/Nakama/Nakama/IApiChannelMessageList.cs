using System.Collections.Generic;

namespace Nakama;

public interface IApiChannelMessageList
{
	string CacheableCursor { get; }

	IEnumerable<IApiChannelMessage> Messages { get; }

	string NextCursor { get; }

	string PrevCursor { get; }
}
