using System.Runtime.Serialization;

namespace Nakama;

internal class ApiReadStorageObjectId : IApiReadStorageObjectId
{
	[DataMember(Name = "collection")]
	[Preserve]
	public string Collection { get; set; }

	[Preserve]
	[DataMember(Name = "key")]
	public string Key { get; set; }

	[DataMember(Name = "user_id")]
	[Preserve]
	public string UserId { get; set; }

	public override string ToString()
	{
		return null;
	}
}
