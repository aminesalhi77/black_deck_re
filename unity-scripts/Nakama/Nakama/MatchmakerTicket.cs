using System.Runtime.Serialization;

namespace Nakama;

internal class MatchmakerTicket
{
	[DataMember(Name = "ticket")]
	[Preserve]
	public string Ticket { get; set; }
}
