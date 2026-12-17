using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiReadStorageObjectsRequest
{
	[IgnoreDataMember]
	public IEnumerable<IApiReadStorageObjectId> ObjectIds => null;

	[DataMember(Name = "object_ids")]
	[Preserve]
	public List<ApiReadStorageObjectId> _objectIds { get; set; }

	public override string ToString()
	{
		return null;
	}
}
