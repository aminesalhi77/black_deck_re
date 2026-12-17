using System.Runtime.Serialization;

namespace Nakama;

internal class UserGroupListUserGroup
{
	[DataMember(Name = "group")]
	[Preserve]
	public ApiGroup _group { get; set; }

	[DataMember(Name = "state")]
	[Preserve]
	public int State { get; set; }
}
