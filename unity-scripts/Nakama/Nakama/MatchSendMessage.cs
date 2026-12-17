using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class MatchSendMessage
{
	[Preserve]
	[DataMember(Name = "match_id")]
	public string MatchId { get; set; }

	[DataMember(Name = "op_code")]
	[Preserve]
	public string OpCode { get; set; }

	[DataMember(Name = "presences")]
	[Preserve]
	public List<UserPresence> Presences { get; set; }

	[DataMember(Name = "data")]
	[Preserve]
	public string State { get; set; }
}
