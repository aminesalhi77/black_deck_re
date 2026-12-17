using System.Runtime.Serialization;

namespace Nakama;

internal class PartyClose : IPartyClose
{
	[Preserve]
	[DataMember(Name = "party_id")]
	public string PartyId { get; set; }
}
