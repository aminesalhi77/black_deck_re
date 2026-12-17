using System.Runtime.Serialization;

namespace Nakama;

internal class StatusUpdateMessage
{
	[DataMember(Name = "status")]
	[Preserve]
	public string Status { get; set; }
}
