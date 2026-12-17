using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiSessionRefreshRequest
{
	[DataMember(Name = "token")]
	[Preserve]
	public string Token { get; set; }

	[IgnoreDataMember]
	public IDictionary<string, string> Vars => null;

	[DataMember(Name = "vars")]
	[Preserve]
	public Dictionary<string, string> _vars { get; set; }

	public override string ToString()
	{
		return null;
	}
}
