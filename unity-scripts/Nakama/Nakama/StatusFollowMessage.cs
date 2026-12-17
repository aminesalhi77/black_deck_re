using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class StatusFollowMessage
{
	[Preserve]
	[DataMember(Name = "user_ids")]
	public List<string> UserIds { get; set; }

	[DataMember(Name = "usernames")]
	[Preserve]
	public List<string> Usernames { get; set; }
}
