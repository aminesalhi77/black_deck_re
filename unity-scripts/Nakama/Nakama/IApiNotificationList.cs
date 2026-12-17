using System.Collections.Generic;

namespace Nakama;

public interface IApiNotificationList
{
	string CacheableCursor { get; }

	IEnumerable<IApiNotification> Notifications { get; }
}
