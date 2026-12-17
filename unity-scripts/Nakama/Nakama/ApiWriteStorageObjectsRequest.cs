using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiWriteStorageObjectsRequest
{
	[IgnoreDataMember]
	public IEnumerable<IApiWriteStorageObject> Objects => null;

	[Preserve]
	[DataMember(Name = "objects")]
	public List<ApiWriteStorageObject> _objects { get; set; }

	public override string ToString()
	{
		return null;
	}
}
