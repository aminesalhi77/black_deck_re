namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal abstract class FileSystemBase : IFileSystem
{

	protected FileSystemBase() { }

	public abstract bool CreateDirectory(string path) { }

	public abstract bool CreateFileForWriting(string path, out Stream fileStream) { }

	public abstract bool DeleteFile(string path) { }

	public override bool DirectoryExists(string path) { }

	public override IEnumerable<String> EnumerateFiles(string path) { }

	public override IEnumerable<String> EnumerateFiles(string path, string searchPattern) { }

	public override bool FileExists(string path) { }

	public override DateTimeOffset GetFileCreationTime(string path) { }

	public abstract bool MoveFile(string sourceFileName, string destFileName, bool overwrite = false) { }

	public override Stream OpenFileForReading(string path) { }

	public override string ReadAllTextFromFile(string path) { }

	public abstract bool WriteAllTextToFile(string path, string contents) { }

}

