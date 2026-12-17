namespace System.IO;

public static class Directory
{

	public static DirectoryInfo CreateDirectory(string path) { }

	public static void Delete(string path, bool recursive) { }

	public static IEnumerable<String> EnumerateDirectories(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	public static IEnumerable<String> EnumerateDirectories(string path, string searchPattern, SearchOption searchOption) { }

	public static IEnumerable<String> EnumerateFiles(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	public static IEnumerable<String> EnumerateFiles(string path, string searchPattern, SearchOption searchOption) { }

	public static IEnumerable<String> EnumerateFiles(string path) { }

	public static IEnumerable<String> EnumerateFiles(string path, string searchPattern) { }

	public static IEnumerable<String> EnumerateFileSystemEntries(string path) { }

	public static IEnumerable<String> EnumerateFileSystemEntries(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	public static bool Exists(string path) { }

	public static string GetCurrentDirectory() { }

	public static String[] GetFiles(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	public static String[] GetFiles(string path, string searchPattern, SearchOption searchOption) { }

	public static String[] GetFiles(string path, string searchPattern) { }

	public static String[] GetFiles(string path) { }

	public static String[] GetLogicalDrives() { }

	internal static string InsecureGetCurrentDirectory() { }

	internal static IEnumerable<String> InternalEnumeratePaths(string path, string searchPattern, SearchTarget searchTarget, EnumerationOptions options) { }

	internal static string InternalGetDirectoryRoot(string path) { }

	public static void Move(string sourceDirName, string destDirName) { }

}

