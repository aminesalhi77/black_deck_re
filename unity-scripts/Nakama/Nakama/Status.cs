using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class Status
{
	[Preserve]
	[DataMember(Name = "presences")]
	public List<UserPresence> PresencesField { get; set; }
}
