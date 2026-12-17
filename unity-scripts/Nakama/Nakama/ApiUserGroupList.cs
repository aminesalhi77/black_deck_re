using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiUserGroupList
{
	[Preserve]
	[DataMember(Name = "cursor")]
	public string Cursor { get; set; }

	[DataMember(Name = "user_groups")]
	[Preserve]
	public List<UserGroupListUserGroup> _userGroups { get; set; }
}
