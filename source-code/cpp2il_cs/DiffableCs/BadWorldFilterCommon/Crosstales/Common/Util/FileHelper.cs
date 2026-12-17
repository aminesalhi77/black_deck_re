namespace Crosstales.Common.Util;

[Nullable(0)]
[NullableContext(1)]
public abstract class FileHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, Boolean> <>9__9_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<String, String> <>9__9_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetFilesForName>b__9_0(string extension) { }

		[NullableContext(0)]
		internal string <GetFilesForName>b__9_1(string q) { }

	}

	private static string applicationDataPath; //Field offset: 0x0

	public static string StreamingAssetsPath
	{
		 get { } //Length: 220
	}

	private static FileHelper() { }

	protected FileHelper() { }

	private static void copyAll(DirectoryInfo source, DirectoryInfo target) { }

	public static void CopyFile(string sourceFile, string destFile, bool move = false) { }

	public static void CopyPath(string sourcePath, string destPath, bool move = false) { }

	public static bool FileHasInvalidChars(string file) { }

	public static string get_StreamingAssetsPath() { }

	public static String[] GetDirectories(string path, bool isRecursive = false) { }

	public static String[] GetDrives() { }

	public static String[] GetFiles(string path, bool isRecursive = false, String[] extensions) { }

	public static String[] GetFilesForName(string path, bool isRecursive = false, String[] filenames) { }

	[RuntimeInitializeOnLoadMethod]
	private static void initialize() { }

	public static void OpenFile(string file) { }

	public static bool PathHasInvalidChars(string path) { }

	public static void ShowFile(string file) { }

	public static void ShowPath(string path) { }

	public static string ValidateFile(string path) { }

	public static string ValidatePath(string path, bool addEndDelimiter = true, bool preserveFile = true) { }

}

