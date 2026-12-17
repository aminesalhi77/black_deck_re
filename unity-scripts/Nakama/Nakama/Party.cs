using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class Party : IParty
{
	[DataMember(Name = "party_id")]
	[Preserve]
	public string Id { get; set; }

	[DataMember(Name = "open")]
	[Preserve]
	public bool Open { get; set; }

	[DataMember(Name = "max_size")]
	[Preserve]
	public int MaxSize { get; set; }

	[Preserve]
	[DataMember(Name = "self")]
	public UserPresence SelfField { get; set; }

	[DataMember(Name = "leader")]
	[Preserve]
	public UserPresence LeaderField { get; set; }

	[DataMember(Name = "presences")]
	[Preserve]
	public List<UserPresence> PresencesField { get; set; }
}
