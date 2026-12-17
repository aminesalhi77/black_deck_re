using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiFriendList
{
	[DataMember(Name = "cursor")]
	[Preserve]
	public string Cursor { get; set; }

	[DataMember(Name = "friends")]
	[Preserve]
	public List<ApiFriend> _friends { get; set; }
}
