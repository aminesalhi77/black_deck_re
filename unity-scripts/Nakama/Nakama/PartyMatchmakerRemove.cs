using System.Runtime.Serialization;

namespace Nakama;

internal class PartyMatchmakerRemove
{
	[Preserve]
	[DataMember(Name = "party_id")]
	public string PartyId { get; set; }

	[Preserve]
	[DataMember(Name = "ticket")]
	public string Ticket { get; set; }
}
