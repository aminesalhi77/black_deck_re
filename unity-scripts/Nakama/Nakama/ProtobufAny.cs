using System.Runtime.Serialization;

namespace Nakama;

internal class ProtobufAny
{
	[DataMember(Name = "@type")]
	[Preserve]
	public string type { get; set; }
}
