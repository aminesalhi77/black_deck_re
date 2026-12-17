using System.Runtime.Serialization;

namespace Nakama;

internal class ApiWriteStorageObject : IApiWriteStorageObject
{
	[DataMember(Name = "collection")]
	[Preserve]
	public string Collection { get; set; }

	[Preserve]
	[DataMember(Name = "key")]
	public string Key { get; set; }

	[Preserve]
	[DataMember(Name = "permission_read")]
	public int PermissionRead { get; set; }

	[Preserve]
	[DataMember(Name = "permission_write")]
	public int PermissionWrite { get; set; }

	[Preserve]
	[DataMember(Name = "value")]
	public string Value { get; set; }

	[DataMember(Name = "version")]
	[Preserve]
	public string Version { get; set; }

	public override string ToString()
	{
		return null;
	}
}
