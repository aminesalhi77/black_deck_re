using System.Runtime.Serialization;

namespace Nakama;

internal class MatchState : IMatchState
{
	private static readonly byte[] NoBytes;

	[Preserve]
	[DataMember(Name = "match_id")]
	public string MatchId { get; set; }

	[DataMember(Name = "op_code")]
	[Preserve]
	public string OpCodeField { get; set; }

	[Preserve]
	[DataMember(Name = "data")]
	public string StateField { get; set; }

	[Preserve]
	[DataMember(Name = "presence")]
	public UserPresence UserPresenceField { get; set; }
}
