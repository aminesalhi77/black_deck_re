using System.Runtime.Serialization;

namespace Nakama;

internal class PartyLeave
{
	[DataMember(Name = "party_id")]
	[Preserve]
	public string PartyId { get; set; }
}
