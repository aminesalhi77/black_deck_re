using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiUsers
{
	[DataMember(Name = "users")]
	[Preserve]
	public List<ApiUser> _users { get; set; }
}
