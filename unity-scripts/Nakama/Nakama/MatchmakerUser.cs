using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class MatchmakerUser
{
	[DataMember(Name = "numeric_properties")]
	[Preserve]
	public Dictionary<string, double> _numericProperties { get; set; }

	[Preserve]
	[DataMember(Name = "presence")]
	public UserPresence _presence { get; set; }

	[DataMember(Name = "string_properties")]
	[Preserve]
	public Dictionary<string, string> _stringProperties { get; set; }
}
