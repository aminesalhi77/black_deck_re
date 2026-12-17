using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiEvent
{
	[DataMember(Name = "external")]
	[Preserve]
	public bool External { get; set; }

	[Preserve]
	[DataMember(Name = "name")]
	public string Name { get; set; }

	[DataMember(Name = "properties")]
	[Preserve]
	public Dictionary<string, string> _properties { get; set; }

	[DataMember(Name = "timestamp")]
	[Preserve]
	public string Timestamp { get; set; }
}
