using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class MatchmakerAddMessage
{
	[DataMember(Name = "max_count")]
	[Preserve]
	public int MaxCount { get; set; }

	[DataMember(Name = "min_count")]
	[Preserve]
	public int MinCount { get; set; }

	[DataMember(Name = "numeric_properties")]
	[Preserve]
	public Dictionary<string, double> NumericProperties { get; set; }

	[DataMember(Name = "query")]
	[Preserve]
	public string Query { get; set; }

	[Preserve]
	[DataMember(Name = "string_properties")]
	public Dictionary<string, string> StringProperties { get; set; }

	[DataMember(Name = "count_multiple")]
	[Preserve]
	public int? CountMultiple { get; set; }
}
