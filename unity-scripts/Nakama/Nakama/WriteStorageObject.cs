namespace Nakama;

public class WriteStorageObject : IApiWriteStorageObject
{
	public string Collection { get; set; }

	public string Key { get; set; }

	public int PermissionRead { get; }

	public int PermissionWrite { get; }

	public string Value { get; set; }

	public string Version { get; }
}
