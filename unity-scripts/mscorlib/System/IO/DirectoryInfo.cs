using System.Collections.Generic;
using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public sealed class DirectoryInfo : FileSystemInfo
{
	public DirectoryInfo(string path)
	{
	}

	internal DirectoryInfo(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false)
	{
	}

	private void Init(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false)
	{
	}

	public DirectoryInfo CreateSubdirectory(string path)
	{
		return null;
	}

	public FileInfo[] GetFiles()
	{
		return null;
	}

	public FileInfo[] GetFiles(string searchPattern, EnumerationOptions enumerationOptions)
	{
		return null;
	}

	public DirectoryInfo[] GetDirectories()
	{
		return null;
	}

	public DirectoryInfo[] GetDirectories(string searchPattern, EnumerationOptions enumerationOptions)
	{
		return null;
	}

	internal static IEnumerable<FileSystemInfo> InternalEnumerateInfos(string path, string searchPattern, SearchTarget searchTarget, EnumerationOptions options)
	{
		return null;
	}

	private DirectoryInfo(SerializationInfo info, StreamingContext context)
	{
	}
}
