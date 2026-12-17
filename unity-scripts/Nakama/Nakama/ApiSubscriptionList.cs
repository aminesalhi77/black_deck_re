using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiSubscriptionList : IApiSubscriptionList
{
	[DataMember(Name = "cursor")]
	[Preserve]
	public string Cursor { get; set; }

	[DataMember(Name = "prev_cursor")]
	[Preserve]
	public string PrevCursor { get; set; }

	[IgnoreDataMember]
	public IEnumerable<IApiValidatedSubscription> ValidatedSubscriptions => null;

	[Preserve]
	[DataMember(Name = "validated_subscriptions")]
	public List<ApiValidatedSubscription> _validatedSubscriptions { get; set; }
}
