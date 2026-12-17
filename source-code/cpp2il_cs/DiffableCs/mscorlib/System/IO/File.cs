namespace System.IO;

public static class File
{
	[CompilerGenerated]
	private struct <InternalReadAllTextAsync>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public string path; //Field offset: 0x20
		public Encoding encoding; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private Char[] <buffer>5__2; //Field offset: 0x38
		private StreamReader <sr>5__3; //Field offset: 0x40
		private StringBuilder <sb>5__4; //Field offset: 0x48
		private ConfiguredValueTaskAwaiter<Int32> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InternalWriteAllTextAsync>d__81 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string contents; //Field offset: 0x20
		public StreamWriter sw; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private Char[] <buffer>5__2; //Field offset: 0x38
		private int <count>5__3; //Field offset: 0x40
		private int <index>5__4; //Field offset: 0x44
		private int <batchSize>5__5; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static Encoding s_UTF8NoBOM; //Field offset: 0x0

	private static Encoding UTF8NoBOM
	{
		private get { } //Length: 156
	}

	private static StreamReader AsyncStreamReader(string path, Encoding encoding) { }

	private static StreamWriter AsyncStreamWriter(string path, Encoding encoding, bool append) { }

	public static void Copy(string sourceFileName, string destFileName) { }

	public static void Copy(string sourceFileName, string destFileName, bool overwrite) { }

	public static FileStream Create(string path) { }

	public static FileStream Create(string path, int bufferSize) { }

	public static void Delete(string path) { }

	public static bool Exists(string path) { }

	private static Encoding get_UTF8NoBOM() { }

	public static FileAttributes GetAttributes(string path) { }

	public static DateTime GetLastWriteTimeUtc(string path) { }

	private static string InternalReadAllText(string path, Encoding encoding) { }

	[AsyncStateMachine(typeof(<InternalReadAllTextAsync>d__67))]
	private static Task<String> InternalReadAllTextAsync(string path, Encoding encoding, CancellationToken cancellationToken) { }

	private static void InternalWriteAllBytes(string path, Byte[] bytes) { }

	[AsyncStateMachine(typeof(<InternalWriteAllTextAsync>d__81))]
	private static Task InternalWriteAllTextAsync(StreamWriter sw, string contents, CancellationToken cancellationToken) { }

	public static void Move(string sourceFileName, string destFileName) { }

	public static FileStream Open(string path, FileMode mode, FileAccess access, FileShare share) { }

	public static FileStream Open(string path, FileMode mode) { }

	public static FileStream OpenRead(string path) { }

	public static StreamReader OpenText(string path) { }

	public static FileStream OpenWrite(string path) { }

	public static Byte[] ReadAllBytes(string path) { }

	private static Byte[] ReadAllBytesUnknownLength(FileStream fs) { }

	public static string ReadAllText(string path) { }

	public static Task<String> ReadAllTextAsync(string path, CancellationToken cancellationToken = null) { }

	public static Task<String> ReadAllTextAsync(string path, Encoding encoding, CancellationToken cancellationToken = null) { }

	public static void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName) { }

	public static void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors) { }

	public static void WriteAllBytes(string path, Byte[] bytes) { }

	public static void WriteAllText(string path, string contents) { }

	public static Task WriteAllTextAsync(string path, string contents, Encoding encoding, CancellationToken cancellationToken = null) { }

	public static Task WriteAllTextAsync(string path, string contents, CancellationToken cancellationToken = null) { }

}

