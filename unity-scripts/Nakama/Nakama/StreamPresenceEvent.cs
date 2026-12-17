using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class StreamPresenceEvent : IStreamPresenceEvent
{
	[Preserve]
	[DataMember(Name = "leaves")]
	public List<UserPresence> LeavesField { get; set; }

	[Preserve]
	[DataMember(Name = "joins")]
	public List<UserPresence> JoinsField { get; set; }

	[DataMember(Name = "stream")]
	[Preserve]
	public Stream StreamField { get; set; }
}
