using System.Runtime.Serialization;

namespace Nakama;

internal class GroupUserListGroupUser
{
	[DataMember(Name = "state")]
	[Preserve]
	public int State { get; set; }

	[Preserve]
	[DataMember(Name = "user")]
	public ApiUser _user { get; set; }
}
