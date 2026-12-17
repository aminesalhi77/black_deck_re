using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiStorageObjectList
{
	[DataMember(Name = "cursor")]
	[Preserve]
	public string Cursor { get; set; }

	[DataMember(Name = "objects")]
	[Preserve]
	public List<ApiStorageObject> _objects { get; set; }
}
