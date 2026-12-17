using System.Runtime.Serialization;

namespace Nakama;

internal class PartyData : IPartyData
{
	private static readonly byte[] NoBytes;

	[Preserve]
	[DataMember(Name = "party_id")]
	public string PartyId { get; set; }

	[Preserve]
	[DataMember(Name = "presence")]
	public UserPresence PresenceField { get; set; }

	[DataMember(Name = "op_code")]
	[Preserve]
	public string OpCodeField { get; set; }

	[Preserve]
	[DataMember(Name = "data")]
	public string DataField { get; set; }
}
