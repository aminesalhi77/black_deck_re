using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiAccountSteam
{
	[Preserve]
	[DataMember(Name = "token")]
	public string Token { get; set; }

	[Preserve]
	[DataMember(Name = "vars")]
	public Dictionary<string, string> _vars { get; set; }
}
