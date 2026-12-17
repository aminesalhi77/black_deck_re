using System.Runtime.Serialization;

namespace Nakama;

internal class MatchCreateMessage
{
	[DataMember(Name = "name")]
	[Preserve]
	public string Name { get; set; }
}
