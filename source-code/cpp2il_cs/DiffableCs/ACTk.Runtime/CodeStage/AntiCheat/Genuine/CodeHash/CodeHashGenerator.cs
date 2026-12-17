namespace CodeStage.AntiCheat.Genuine.CodeHash;

[Nullable(0)]
[NullableContext(1)]
public class CodeHashGenerator : ICodeHashGenerator
{
	[CompilerGenerated]
	private struct <CalculationAwaiter>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public CodeHashGenerator <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static HashGeneratorResultHandler HashGenerated; //Field offset: 0x0
	private static CodeHashGenerator _getOrCreateInstance; //Field offset: 0x8
	private BaseWorker currentWorker; //Field offset: 0x10

	public static event HashGeneratorResultHandler HashGenerated
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	private static CodeHashGenerator GetOrCreateInstance
	{
		private get { } //Length: 128
	}

	public override bool IsBusy
	{
		 get { } //Length: 32
	}

	public CodeHashGenerator() { }

	[CompilerGenerated]
	public static void add_HashGenerated(HashGeneratorResultHandler value) { }

	public static CodeHashGenerator AddToSceneOrGetExisting() { }

	[AsyncStateMachine(typeof(<CalculationAwaiter>d__16))]
	private UniTaskVoid CalculationAwaiter(CancellationToken token) { }

	private override ICodeHashGenerator CodeStage.AntiCheat.Genuine.CodeHash.ICodeHashGenerator.Generate(CancellationToken token) { }

	public static ICodeHashGenerator Generate(CancellationToken token) { }

	private ICodeHashGenerator GenerateInternal(CancellationToken token) { }

	private static CodeHashGenerator get_GetOrCreateInstance() { }

	public override bool get_IsBusy() { }

	internal static FileFilter[] GetFileFiltersAndroid(bool il2Cpp) { }

	internal static FileFilter[] GetFileFiltersStandaloneWindows(bool il2Cpp) { }

	public static bool IsTargetPlatformCompatible() { }

	[CompilerGenerated]
	public static void remove_HashGenerated(HashGeneratorResultHandler value) { }

}

