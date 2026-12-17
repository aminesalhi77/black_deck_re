using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class PartyJoinRequest : IPartyJoinRequest
{
	[DataMember(Name = "party_id")]
	[Preserve]
	public string PartyId { get; set; }

	[DataMember(Name = "presences")]
	[Preserve]
	public List<UserPresence> PresencesField { get; set; }
}
