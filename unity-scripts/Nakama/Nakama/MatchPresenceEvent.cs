using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class MatchPresenceEvent : IMatchPresenceEvent
{
	[Preserve]
	[DataMember(Name = "joins")]
	public List<UserPresence> _joins { get; set; }

	[Preserve]
	[DataMember(Name = "leaves")]
	public List<UserPresence> _leaves { get; set; }

	[DataMember(Name = "match_id")]
	[Preserve]
	public string MatchId { get; set; }
}
