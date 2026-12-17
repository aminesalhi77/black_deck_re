namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class FileSystemService
{
	private readonly object _lockObject; //Field offset: 0x10
	private readonly string _filePath; //Field offset: 0x18

	public FileSystemService(string fileName) { }

	private void CheckIfFileExist() { }

	public bool IsFileExist() { }

	public string ReadFile() { }

	public void SaveData(T data) { }

	private void SaveFile(string data) { }

	public void SaveFile(Byte[] data) { }

}

