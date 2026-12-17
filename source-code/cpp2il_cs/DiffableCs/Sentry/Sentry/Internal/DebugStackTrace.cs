namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class DebugStackTrace : SentryStackTrace
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<EnhancedStackFrame, RealStackFrame> <>9__15_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<StackFrame, RealStackFrame> <>9__15_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal RealStackFrame <CreateFrames>b__15_0(EnhancedStackFrame p) { }

		[NullableContext(0)]
		internal RealStackFrame <CreateFrames>b__15_1(StackFrame p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public SentryOptions options; //Field offset: 0x10
		public int skipFrames; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		[NullableContext(2)]
		internal bool <Create>b__0(string frameInfo) { }

	}

	[CompilerGenerated]
	private sealed class <CreateFrames>d__15 : IEnumerable<SentryStackFrame>, IEnumerable, IEnumerator<SentryStackFrame>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private SentryStackFrame <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public DebugStackTrace <>4__this; //Field offset: 0x28
		[Nullable(0)]
		private StackTrace stackTrace; //Field offset: 0x30
		[Nullable(0)]
		public StackTrace <>3__stackTrace; //Field offset: 0x38
		private bool isCurrentStackTrace; //Field offset: 0x40
		public bool <>3__isCurrentStackTrace; //Field offset: 0x41
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private Func<String, Boolean> skipFrame; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public Func<String, Boolean> <>3__skipFrame; //Field offset: 0x50
		private bool <firstFrame>5__2; //Field offset: 0x58
		[Nullable(0)]
		private IEnumerator<RealStackFrame> <>7__wrap2; //Field offset: 0x60

		private override SentryStackFrame System.Collections.Generic.IEnumerator<Sentry.SentryStackFrame>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <CreateFrames>d__15(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<SentryStackFrame> System.Collections.Generic.IEnumerable<Sentry.SentryStackFrame>.GetEnumerator() { }

		[DebuggerHidden]
		private override SentryStackFrame System.Collections.Generic.IEnumerator<Sentry.SentryStackFrame>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static readonly Regex RegexAsyncFunctionName; //Field offset: 0x0
	private static readonly Regex RegexAnonymousFunction; //Field offset: 0x8
	private static readonly Regex RegexAsyncReturn; //Field offset: 0x10
	private static readonly Regex RegexNativeAOTInfo; //Field offset: 0x18
	private readonly SentryOptions _options; //Field offset: 0x20
	private readonly Dictionary<Guid, Int32> _debugImageIndexByModule; //Field offset: 0x28
	private bool _debugImagesMerged; //Field offset: 0x30
	[CompilerGenerated]
	private readonly List<DebugImage> <DebugImages>k__BackingField; //Field offset: 0x38

	protected List<DebugImage> DebugImages
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static DebugStackTrace() { }

	internal DebugStackTrace(SentryOptions options) { }

	private Nullable<Int32> AddManagedModuleDebugImage(Module module) { }

	internal static DebugStackTrace Create(SentryOptions options, StackTrace stackTrace, bool isCurrentStackTrace, int skipFrames = 0) { }

	internal static DebugStackTrace Create(SentryOptions options, StackTrace stackTrace, bool isCurrentStackTrace, Func<String, Boolean> skipFrame) { }

	internal SentryStackFrame CreateFrame(IStackFrame stackFrame) { }

	[IteratorStateMachine(typeof(<CreateFrames>d__15))]
	[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
	private IEnumerable<SentryStackFrame> CreateFrames(StackTrace stackTrace, bool isCurrentStackTrace, Func<String, Boolean> skipFrame) { }

	internal static void DemangleAnonymousFunction(SentryStackFrame frame) { }

	private static void DemangleAsyncFunctionName(SentryStackFrame frame) { }

	private static void DemangleLambdaReturnType(SentryStackFrame frame) { }

	[CompilerGenerated]
	protected List<DebugImage> get_DebugImages() { }

	internal static DebugImage GetManagedModuleDebugImage(Module module, SentryOptions options) { }

	private static string GetRelativeAddressMode(int moduleIndex) { }

	internal void MergeDebugImagesInto(SentryEvent event) { }

	[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
	private SentryStackFrame TryCreateManagedFrame(IStackFrame stackFrame) { }

	[UnconditionalSuppressMessage("SingleFile", "IL3002: calling members marked with 'RequiresAssemblyFilesAttribute'", Justification = "Non-trimmable code is avoided at runtime")]
	private static PEReader TryReadAssemblyFromDisk(Module module, SentryOptions options, out string assemblyName) { }

}

