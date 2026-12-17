using System.IO;
using UnityEngine;

namespace Crosstales.Common.Util;

public abstract class FileHelper
{
	private static string applicationDataPath;

	public static string StreamingAssetsPath => null;

	static FileHelper()
	{
	}

	[RuntimeInitializeOnLoadMethod]
	private static void initialize()
	{
	}

	public static string ValidatePath(string path, bool addEndDelimiter = true, bool preserveFile = true)
	{
		return null;
	}

	public static string ValidateFile(string path)
	{
		return null;
	}

	public static bool PathHasInvalidChars(string path)
	{
		return false;
	}

	public static bool FileHasInvalidChars(string file)
	{
		return false;
	}

	public static string[] GetFilesForName(string path, bool isRecursive = false, params string[] filenames)
	{
		return null;
	}

	public static string[] GetFiles(string path, bool isRecursive = false, params string[] extensions)
	{
		return null;
	}

	public static string[] GetDirectories(string path, bool isRecursive = false)
	{
		return null;
	}

	public static string[] GetDrives()
	{
		return null;
	}

	public static void CopyPath(string sourcePath, string destPath, bool move = false)
	{
	}

	public static void CopyFile(string sourceFile, string destFile, bool move = false)
	{
	}

	public static void ShowPath(string path)
	{
	}

	public static void ShowFile(string file)
	{
	}

	public static void OpenFile(string file)
	{
	}

	private static void copyAll(DirectoryInfo source, DirectoryInfo target)
	{
	}
}
