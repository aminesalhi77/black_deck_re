using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiDeleteStorageObjectsRequest
{
	[Preserve]
	[DataMember(Name = "object_ids")]
	public List<ApiDeleteStorageObjectId> _objectIds { get; set; }
}
