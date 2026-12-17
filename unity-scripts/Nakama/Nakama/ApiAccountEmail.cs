using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiAccountEmail
{
	[DataMember(Name = "email")]
	[Preserve]
	public string Email { get; set; }

	[DataMember(Name = "password")]
	[Preserve]
	public string Password { get; set; }

	[DataMember(Name = "vars")]
	[Preserve]
	public Dictionary<string, string> _vars { get; set; }
}
