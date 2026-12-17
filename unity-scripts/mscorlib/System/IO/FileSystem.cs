namespace System.IO;

internal static class FileSystem
{
	private static bool CopyDanglingSymlink(string sourceFullPath, string destFullPath)
	{
		return false;
	}

	public static void CopyFile(string sourceFullPath, string destFullPath, bool overwrite)
	{
	}

	private static void LinkOrCopyFile(string sourceFullPath, string destFullPath)
	{
	}

	public static void ReplaceFile(string sourceFullPath, string destFullPath, string destBackupFullPath, bool ignoreMetadataErrors)
	{
	}

	public static void MoveFile(string sourceFullPath, string destFullPath)
	{
	}

	public static void DeleteFile(string fullPath)
	{
	}

	public static void CreateDirectory(string fullPath)
	{
	}

	public static void MoveDirectory(string sourceFullPath, string destFullPath)
	{
	}

	public static void RemoveDirectory(string fullPath, bool recursive)
	{
	}

	private static void RemoveDirectoryInternal(DirectoryInfo directory, bool recursive, bool throwOnTopLevelDirectoryNotFound)
	{
	}

	public static bool DirectoryExists(ReadOnlySpan<char> fullPath)
	{
		return false;
	}

	private static bool DirectoryExists(ReadOnlySpan<char> fullPath, out Interop.ErrorInfo errorInfo)
	{
		errorInfo = default;
		return false;
	}

	public static bool FileExists(ReadOnlySpan<char> fullPath)
	{
		return false;
	}

	private static bool FileExists(ReadOnlySpan<char> fullPath, int fileType, out Interop.ErrorInfo errorInfo)
	{
		errorInfo = default;
		return false;
	}

	private static bool ShouldIgnoreDirectory(string name)
	{
		return false;
	}

	public static FileAttributes GetAttributes(string fullPath)
	{
		return (FileAttributes)0;
	}

	public static DateTimeOffset GetLastWriteTime(string fullPath)
	{
		return default;
	}

	public static string[] GetLogicalDrives()
	{
		return null;
	}
}
