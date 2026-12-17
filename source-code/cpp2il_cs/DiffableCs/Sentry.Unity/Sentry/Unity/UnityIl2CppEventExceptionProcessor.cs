namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class UnityIl2CppEventExceptionProcessor : ISentryEventExceptionProcessor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"se", "ex"})]
		public static Func<SentryException, Exception, ValueTuple`2<SentryException, Exception>> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal List<DebugImageInfo> <.cctor>b__11_0() { }

		[NullableContext(0)]
		internal ValueTuple<SentryException, Exception> <Process>b__4_0(SentryException se, Exception ex) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public string mainImageUUID; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal bool <Process>b__1(DebugImageInfo info) { }

	}

	[CompilerGenerated]
	private sealed class <EnumerateChainedExceptions>d__9 : IEnumerable<Exception>, IEnumerable, IEnumerator<Exception>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Exception <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		private Exception exception; //Field offset: 0x28
		[Nullable(0)]
		public Exception <>3__exception; //Field offset: 0x30
		[Nullable(0)]
		public UnityIl2CppEventExceptionProcessor <>4__this; //Field offset: 0x38
		[Nullable(0)]
		private IEnumerator<Exception> <>7__wrap1; //Field offset: 0x40

		private override Exception System.Collections.Generic.IEnumerator<System.Exception>.Current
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
		public <EnumerateChainedExceptions>d__9(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Exception> System.Collections.Generic.IEnumerable<System.Exception>.GetEnumerator() { }

		[DebuggerHidden]
		private override Exception System.Collections.Generic.IEnumerator<System.Exception>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Nullable(0)]
	private class DebugImageInfo
	{
		public readonly DebugImage Image; //Field offset: 0x10
		public readonly Nullable<Int64> StartAddress; //Field offset: 0x18
		public readonly Nullable<Int64> EndAddress; //Field offset: 0x28

		public DebugImageInfo(DebugImage image) { }

		public bool ContainsAddress(long address) { }

	}

	private static SentryUnityOptions Options; //Field offset: 0x0
	private static ISentryUnityInfo UnityInfo; //Field offset: 0x8
	private static readonly Lazy<List`1<DebugImageInfo>> DebugImagesSorted; //Field offset: 0x10
	private readonly Il2CppMethods _il2CppMethods; //Field offset: 0x10

	private static UnityIl2CppEventExceptionProcessor() { }

	public UnityIl2CppEventExceptionProcessor(SentryUnityOptions options, ISentryUnityInfo unityInfo) { }

	[IteratorStateMachine(typeof(<EnumerateChainedExceptions>d__9))]
	private IEnumerable<Exception> EnumerateChainedExceptions(Exception exception) { }

	[NullableContext(2)]
	private static DebugImage FindDebugImageContainingAddress(long instructionAddress) { }

	private NativeStackTrace GetNativeStackTrace(Exception e) { }

	[NullableContext(2)]
	internal static string NormalizeUuid(string value) { }

	public override void Process(Exception incomingException, SentryEvent sentryEvent) { }

}

