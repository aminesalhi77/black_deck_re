using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class RpcStatus
{
	[DataMember(Name = "code")]
	[Preserve]
	public int Code { get; set; }

	[Preserve]
	[DataMember(Name = "details")]
	public List<ProtobufAny> _details { get; set; }

	[DataMember(Name = "message")]
	[Preserve]
	public string Message { get; set; }
}
