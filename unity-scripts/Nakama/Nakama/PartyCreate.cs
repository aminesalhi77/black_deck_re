using System.Runtime.Serialization;

namespace Nakama;

internal class PartyCreate
{
	[Preserve]
	[DataMember(Name = "open")]
	public bool Open { get; set; }

	[Preserve]
	[DataMember(Name = "max_size")]
	public int MaxSize { get; set; }
}
