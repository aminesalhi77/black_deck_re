using System.Runtime.Serialization;

namespace Nakama;

internal class MatchmakerRemoveMessage
{
	[Preserve]
	[DataMember(Name = "ticket")]
	public string Ticket { get; set; }
}
