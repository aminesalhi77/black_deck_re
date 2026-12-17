using System.Runtime.Serialization;

namespace Nakama;

internal class ApiMatch
{
	[DataMember(Name = "authoritative")]
	[Preserve]
	public bool Authoritative { get; set; }

	[DataMember(Name = "handler_name")]
	[Preserve]
	public string HandlerName { get; set; }

	[DataMember(Name = "label")]
	[Preserve]
	public string Label { get; set; }

	[Preserve]
	[DataMember(Name = "match_id")]
	public string MatchId { get; set; }

	[Preserve]
	[DataMember(Name = "size")]
	public int Size { get; set; }

	[Preserve]
	[DataMember(Name = "tick_rate")]
	public int TickRate { get; set; }
}
