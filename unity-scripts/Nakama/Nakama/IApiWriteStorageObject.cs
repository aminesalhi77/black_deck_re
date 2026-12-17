namespace Nakama;

public interface IApiWriteStorageObject
{
	string Collection { get; }

	string Key { get; }

	int PermissionRead { get; }

	int PermissionWrite { get; }

	string Value { get; }

	string Version { get; }
}
