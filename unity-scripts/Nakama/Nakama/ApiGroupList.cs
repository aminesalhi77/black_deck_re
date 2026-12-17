using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiGroupList
{
	[DataMember(Name = "cursor")]
	[Preserve]
	public string Cursor { get; set; }

	[DataMember(Name = "groups")]
	[Preserve]
	public List<ApiGroup> _groups { get; set; }
}
