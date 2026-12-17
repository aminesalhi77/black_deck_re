using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiStorageObjects : IApiStorageObjects
{
	[IgnoreDataMember]
	public IEnumerable<IApiStorageObject> Objects => null;

	[DataMember(Name = "objects")]
	[Preserve]
	public List<ApiStorageObject> _objects { get; set; }
}
