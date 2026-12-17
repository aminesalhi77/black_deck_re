using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiNotificationList : IApiNotificationList
{
	[Preserve]
	[DataMember(Name = "cacheable_cursor")]
	public string CacheableCursor { get; set; }

	[IgnoreDataMember]
	public IEnumerable<IApiNotification> Notifications => null;

	[Preserve]
	[DataMember(Name = "notifications")]
	public List<ApiNotification> _notifications { get; set; }
}
