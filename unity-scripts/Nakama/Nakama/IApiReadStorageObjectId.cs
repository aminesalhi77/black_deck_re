namespace Nakama;

public interface IApiReadStorageObjectId
{
	string Collection { get; }

	string Key { get; }

	string UserId { get; }
}
