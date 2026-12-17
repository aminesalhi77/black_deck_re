namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public static class DataUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, Boolean> <>9__10_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<GroupData, String> <>9__15_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <FilesGetLast>b__15_0(GroupData x) { }

		[NullableContext(0)]
		internal bool <GetAllLocalFiles>b__10_0(string s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public CancellationToken token; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		[NullableContext(0)]
		internal UniTask<Collection> <LoadDataFromFiles>b__0(KeyValuePair<String, FileInfo> file) { }

	}

	[CompilerGenerated]
	private struct <CreateFolders>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string playerId; //Field offset: 0x20
		[Nullable(0)]
		public string sessionId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private bool <result>5__2; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadDataFromFile>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Collection> <>t__builder; //Field offset: 0x8
		public FileInfo fileInfo; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x40
		[Nullable(0)]
		private Collection <result>5__2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private Awaiter<Collection> <>u__1; //Field offset: 0x50
		private Awaiter <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadDataFromFiles>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, Collection>> <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyDictionary<String, FileInfo> fileInfos; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		private Awaiter<Collection[]> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const double MAX_DAYS_OLD = 7; //Field offset: 0x0
	[Nullable(2)]
	public static string PathFolder; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public static Dictionary<String, String> PathFiles; //Field offset: 0x8

	[AsyncStateMachine(typeof(<CreateFolders>d__13))]
	public static UniTask<Boolean> CreateFolders(string playerId, string sessionId, CancellationToken token) { }

	[Pure]
	public static List<DataModelCard> DataCardsLoad(string version, string data) { }

	[Pure]
	public static List<DataModelCard> DataCardsLoad(NetworkPlayerDeck deck) { }

	[Pure]
	public static string DataCardsSave(string version, List<IDataModelCard> cards) { }

	[PublicAPI]
	[Pure]
	public static object DataLoad(string group, Version version, string data) { }

	[PublicAPI]
	[Pure]
	public static object DataLoadBinary(string group, string version, Byte[] data) { }

	[PublicAPI]
	[Pure]
	public static string DataSave(string group, Version version, object data) { }

	public static Byte[] DataSaveBinary(string group, Version version, object data) { }

	public static void DeleteAllLocalFiles(string pathFolder) { }

	public static Dictionary<String, FileInfo> FilesGetLast(IReadOnlyList<String> files) { }

	public static IReadOnlyList<FileInfo> FilesGetOld(IEnumerable<String> files, IReadOnlyDictionary<String, FileInfo> lastLocalFiles) { }

	public static IEnumerable<String> GetAllLocalFiles(string pathFolder) { }

	[AsyncStateMachine(typeof(<LoadDataFromFile>d__12))]
	private static UniTask<Collection> LoadDataFromFile(FileInfo fileInfo, CancellationToken token) { }

	[AsyncStateMachine(typeof(<LoadDataFromFiles>d__11))]
	public static UniTask<Dictionary`2<String, Collection>> LoadDataFromFiles(IReadOnlyDictionary<String, FileInfo> fileInfos, CancellationToken token) { }

}

