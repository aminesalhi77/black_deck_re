using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class MatchmakerMatched : IMatchmakerMatched
{
	[Preserve]
	[DataMember(Name = "match_id")]
	public string MatchId { get; set; }

	[DataMember(Name = "ticket")]
	[Preserve]
	public string Ticket { get; set; }

	[Preserve]
	[DataMember(Name = "token")]
	public string Token { get; set; }

	[DataMember(Name = "users")]
	[Preserve]
	public List<MatchmakerUser> _users { get; set; }

	[DataMember(Name = "self")]
	[Preserve]
	public MatchmakerUser _self { get; set; }
}
