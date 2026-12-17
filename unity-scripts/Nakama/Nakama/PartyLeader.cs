using System.Runtime.Serialization;

namespace Nakama;

internal class PartyLeader : IPartyLeader
{
	[DataMember(Name = "party_id")]
	[Preserve]
	public string PartyId { get; set; }

	[DataMember(Name = "presence")]
	[Preserve]
	public UserPresence PresenceField { get; set; }
}
