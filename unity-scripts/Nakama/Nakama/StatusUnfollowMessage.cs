using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class StatusUnfollowMessage
{
	[Preserve]
	[DataMember(Name = "user_ids")]
	public List<string> UserIds { get; set; }
}
