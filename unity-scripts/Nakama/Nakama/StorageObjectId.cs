namespace Nakama;

public class StorageObjectId : IApiReadStorageObjectId
{
	public string Collection { get; set; }

	public string Key { get; set; }

	public string Version { get; }

	public string UserId { get; set; }

	public override string ToString()
	{
		return null;
	}
}
