using System.Runtime.Serialization;

namespace Nakama;

internal class MatchLeaveMessage
{
	[Preserve]
	[DataMember(Name = "match_id")]
	public string MatchId { get; set; }
}
