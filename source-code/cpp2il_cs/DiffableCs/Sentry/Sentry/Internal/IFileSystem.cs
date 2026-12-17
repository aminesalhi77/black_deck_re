namespace Sentry.Internal;

[NullableContext(1)]
internal interface IFileSystem
{

	public bool CreateDirectory(string path) { }

	public bool CreateFileForWriting(string path, out Stream fileStream) { }

	public bool DeleteFile(string path) { }

	public bool DirectoryExists(string path) { }

	public IEnumerable<String> EnumerateFiles(string path) { }

	public IEnumerable<String> EnumerateFiles(string path, string searchPattern) { }

	public bool FileExists(string path) { }

	public DateTimeOffset GetFileCreationTime(string path) { }

	public bool MoveFile(string sourceFileName, string destFileName, bool overwrite = false) { }

	public Stream OpenFileForReading(string path) { }

	public string ReadAllTextFromFile(string file) { }

	public bool WriteAllTextToFile(string path, string contents) { }

}

