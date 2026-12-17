using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class StatusPresenceEvent : IStatusPresenceEvent
{
	[Preserve]
	[DataMember(Name = "leaves")]
	public List<UserPresence> _leaves { get; set; }

	[Preserve]
	[DataMember(Name = "joins")]
	public List<UserPresence> _joins { get; set; }
}
