using System.Runtime.Serialization;

namespace Nakama;

internal class PartyMemberRemove
{
	[Preserve]
	[DataMember(Name = "party_id")]
	public string PartyId { get; set; }

	[Preserve]
	[DataMember(Name = "presence")]
	public UserPresence Presence { get; set; }
}
