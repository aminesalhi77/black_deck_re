using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public sealed class FileInfo : FileSystemInfo
{
	public long Length => 0L;

	public string DirectoryName => null;

	public DirectoryInfo Directory => null;

	public override string Name => null;

	private FileInfo()
	{
	}

	public FileInfo(string fileName)
	{
	}

	internal FileInfo(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false)
	{
	}

	public FileInfo CopyTo(string destFileName, bool overwrite)
	{
		return null;
	}

	private FileInfo(SerializationInfo info, StreamingContext context)
	{
	}
}
