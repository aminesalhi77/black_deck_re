using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class PartyPresenceEvent : IPartyPresenceEvent
{
	[Preserve]
	[DataMember(Name = "party_id")]
	public string PartyId { get; set; }

	[DataMember(Name = "leaves")]
	[Preserve]
	public List<UserPresence> LeavesField { get; set; }

	[DataMember(Name = "joins")]
	[Preserve]
	public List<UserPresence> JoinsField { get; set; }
}
