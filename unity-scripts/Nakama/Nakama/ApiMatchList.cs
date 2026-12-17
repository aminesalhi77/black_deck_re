using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiMatchList
{
	[DataMember(Name = "matches")]
	[Preserve]
	public List<ApiMatch> _matches { get; set; }
}
