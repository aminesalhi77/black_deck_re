using System.Runtime.Serialization;

namespace Nakama;

internal class PartyMatchmakerTicket : IPartyMatchmakerTicket
{
	[Preserve]
	[DataMember(Name = "party_id")]
	public string PartyId { get; set; }

	[Preserve]
	[DataMember(Name = "ticket")]
	public string Ticket { get; set; }
}
