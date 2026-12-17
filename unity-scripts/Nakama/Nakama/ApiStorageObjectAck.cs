using System.Runtime.Serialization;

namespace Nakama;

internal class ApiStorageObjectAck : IApiStorageObjectAck
{
	[DataMember(Name = "collection")]
	[Preserve]
	public string Collection { get; set; }

	[Preserve]
	[DataMember(Name = "create_time")]
	public string CreateTime { get; set; }

	[DataMember(Name = "key")]
	[Preserve]
	public string Key { get; set; }

	[DataMember(Name = "update_time")]
	[Preserve]
	public string UpdateTime { get; set; }

	[DataMember(Name = "user_id")]
	[Preserve]
	public string UserId { get; set; }

	[DataMember(Name = "version")]
	[Preserve]
	public string Version { get; set; }
}
