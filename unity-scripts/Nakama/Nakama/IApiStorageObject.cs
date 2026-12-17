namespace Nakama;

public interface IApiStorageObject
{
	string Collection { get; }

	string CreateTime { get; }

	string Key { get; }

	string UpdateTime { get; }

	string Value { get; }
}
