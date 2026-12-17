using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class WebSocketErrorMessage
{
	[Preserve]
	[DataMember(Name = "code")]
	public int Code { get; set; }

	[Preserve]
	[DataMember(Name = "context")]
	public Dictionary<string, string> Context { get; set; }

	[Preserve]
	[DataMember(Name = "message")]
	public string Message { get; set; }
}
