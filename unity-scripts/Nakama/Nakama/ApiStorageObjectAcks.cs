using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiStorageObjectAcks : IApiStorageObjectAcks
{
	[IgnoreDataMember]
	public IEnumerable<IApiStorageObjectAck> Acks => null;

	[DataMember(Name = "acks")]
	[Preserve]
	public List<ApiStorageObjectAck> _acks { get; set; }
}
