namespace System.IO;

public sealed class FileInfo : FileSystemInfo
{

	public DirectoryInfo Directory
	{
		 get { } //Length: 104
	}

	public string DirectoryName
	{
		 get { } //Length: 92
	}

	public long Length
	{
		 get { } //Length: 132
	}

	public virtual string Name
	{
		 get { } //Length: 8
	}

	private FileInfo() { }

	public FileInfo(string fileName) { }

	internal FileInfo(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false) { }

	private FileInfo(SerializationInfo info, StreamingContext context) { }

	public FileInfo CopyTo(string destFileName, bool overwrite) { }

	public DirectoryInfo get_Directory() { }

	public string get_DirectoryName() { }

	public long get_Length() { }

	public virtual string get_Name() { }

}

