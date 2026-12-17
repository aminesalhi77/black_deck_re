namespace BlackDeck.SecuredFileOperations;

[Nullable(0)]
[NullableContext(1)]
public struct SecureData
{
	[CompilerGenerated]
	private struct <ObscureAndWrite>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string destinationPath; //Field offset: 0x18
		[Nullable(0)]
		public string notObscured; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private SecureData <obscuredData>5__2; //Field offset: 0x30
		[Nullable(0)]
		private string <finalDestination>5__3; //Field offset: 0x78
		[Nullable(0)]
		private string <tempPath>5__4; //Field offset: 0x80
		private Awaiter <>u__1; //Field offset: 0x88

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Read>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<SecureData> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string filePath; //Field offset: 0x60
		public CancellationToken token; //Field offset: 0x68
		private SecuredFileInfo <fileInfo>5__2; //Field offset: 0x70
		[Nullable(0)]
		private Awaiter<String> <>u__1; //Field offset: 0x98

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Read>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public string filePath; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		[Nullable(0)]
		private Awaiter<SecureData> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteBin>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public string filePath; //Field offset: 0x0
		[Nullable(0)]
		public T obj; //Field offset: 0x0
		[Nullable(0)]
		private FileStream <file>5__2; //Field offset: 0x0
		[Nullable(0)]
		private object <>7__wrap2; //Field offset: 0x0
		private int <>7__wrap3; //Field offset: 0x0
		private TaskAwaiter <>u__1; //Field offset: 0x0
		private ValueTaskAwaiter <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteCryptoBin>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		private int <>7__wrap10; //Field offset: 0x0
		[Nullable(0)]
		private object <>7__wrap9; //Field offset: 0x0
		private int <>7__wrap8; //Field offset: 0x0
		[Nullable(0)]
		private object <>7__wrap7; //Field offset: 0x0
		[Nullable(0)]
		private CryptoStream <cryptoStream>5__7; //Field offset: 0x0
		[Nullable(0)]
		private FileStream <fileStream>5__6; //Field offset: 0x0
		private TaskAwaiter <>u__1; //Field offset: 0x0
		[Nullable(0)]
		private string <dataFilePath>5__5; //Field offset: 0x0
		[Nullable(0)]
		private Aes <aesAlg>5__3; //Field offset: 0x0
		[Nullable(0)]
		private string <fileName>5__2; //Field offset: 0x0
		[Nullable(0)]
		public T obj; //Field offset: 0x0
		public bool isTempFile; //Field offset: 0x0
		[Nullable(0)]
		public string filePath; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		private ICryptoTransform <encryptor>5__4; //Field offset: 0x0
		private ValueTaskAwaiter <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public const string BIN_EXT = ".bin"; //Field offset: 0x0
	public SecuredFileInfo FileInfo; //Field offset: 0x0
	public string NotObscured; //Field offset: 0x28
	public string Obscured; //Field offset: 0x30
	private string Md5OfNotObscured; //Field offset: 0x38
	private string ObscuredKey; //Field offset: 0x40

	private static SecureData FromNotObscured(string destinationPath, string notObscured) { }

	private static SecureData FromObscured(SecuredFileInfo fileInfo, string obscured) { }

	private string GenerateDebugData(bool withFileInfo) { }

	private static Aes LoadAes(string fileName) { }

	public static UniTask ObscureAndWrite(string destinationPath, T obj, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ObscureAndWrite>d__8))]
	private static UniTask ObscureAndWrite(string destinationPath, string notObscured, CancellationToken token) { }

	[AsyncStateMachine(typeof(<Read>d__9`1))]
	public static UniTask<T> Read(string filePath, CancellationToken token) { }

	[AsyncStateMachine(typeof(<Read>d__10))]
	[NullableContext(0)]
	private static UniTask<SecureData> Read(string filePath, CancellationToken token) { }

	[NullableContext(2)]
	private static T ReadBin(string filePath) { }

	[NullableContext(2)]
	private static T ReadCryptoBin(string filePath) { }

	private static void SaveAes(string fileName, Aes aes) { }

	private void SetPrefsKeys(bool andSave) { }

	[AsyncStateMachine(typeof(<WriteBin>d__13`1))]
	private static UniTask WriteBin(string filePath, T obj) { }

	[AsyncStateMachine(typeof(<WriteCryptoBin>d__14`1))]
	private static UniTask WriteCryptoBin(string filePath, T obj, bool isTempFile) { }

}

