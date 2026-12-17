using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class MatchJoinMessage
{
	[DataMember(Name = "match_id")]
	[Preserve]
	public string MatchId { get; set; }

	[DataMember(Name = "token")]
	[Preserve]
	public string Token { get; set; }

	[Preserve]
	[DataMember(Name = "metadata")]
	public IDictionary<string, string> Metadata { get; set; }
}
