namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ReadOnlyFileSystem : FileSystemBase
{

	public ReadOnlyFileSystem() { }

	public virtual bool CreateDirectory(string path) { }

	public virtual bool CreateFileForWriting(string path, out Stream fileStream) { }

	public virtual bool DeleteFile(string path) { }

	public virtual bool MoveFile(string sourceFileName, string destFileName, bool overwrite = false) { }

	public virtual bool WriteAllTextToFile(string path, string contents) { }

}

