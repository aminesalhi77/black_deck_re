using System.Runtime.Serialization;

namespace Nakama;

internal class ApiDeleteStorageObjectId
{
	[DataMember(Name = "collection")]
	[Preserve]
	public string Collection { get; set; }

	[Preserve]
	[DataMember(Name = "key")]
	public string Key { get; set; }

	[Preserve]
	[DataMember(Name = "version")]
	public string Version { get; set; }
}
