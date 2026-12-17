using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiGroupUserList
{
	[DataMember(Name = "cursor")]
	[Preserve]
	public string Cursor { get; set; }

	[DataMember(Name = "group_users")]
	[Preserve]
	public List<GroupUserListGroupUser> _groupUsers { get; set; }
}
