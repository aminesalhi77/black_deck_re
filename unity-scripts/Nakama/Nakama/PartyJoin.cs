using System.Runtime.Serialization;

namespace Nakama;

internal class PartyJoin
{
	[DataMember(Name = "party_id")]
	[Preserve]
	public string PartyId { get; set; }
}
