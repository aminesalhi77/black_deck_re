using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiAccountDevice : IApiAccountDevice
{
	[DataMember(Name = "id")]
	[Preserve]
	public string Id { get; set; }

	[IgnoreDataMember]
	public IDictionary<string, string> Vars => null;

	[Preserve]
	[DataMember(Name = "vars")]
	public Dictionary<string, string> _vars { get; set; }

	public override string ToString()
	{
		return null;
	}
}
