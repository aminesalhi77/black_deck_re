using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class Match
{
	[DataMember(Name = "authoritative")]
	[Preserve]
	public bool Authoritative { get; set; }

	[DataMember(Name = "match_id")]
	[Preserve]
	public string Id { get; set; }

	[DataMember(Name = "label")]
	[Preserve]
	public string Label { get; set; }

	[DataMember(Name = "presences")]
	[Preserve]
	public List<UserPresence> _presences { get; set; }

	[Preserve]
	[DataMember(Name = "size")]
	public int Size { get; set; }

	[DataMember(Name = "self")]
	[Preserve]
	public UserPresence _self { get; set; }
}
