namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class MainExceptionProcessor : ISentryEventExceptionProcessor
{
	[CompilerGenerated]
	private sealed class <WalkExceptions>d__12 : IEnumerable<SentryException>, IEnumerable, IEnumerator<SentryException>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private SentryException <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		private Exception exception; //Field offset: 0x28
		[Nullable(0)]
		public Exception <>3__exception; //Field offset: 0x30
		[Nullable(0)]
		private Counter counter; //Field offset: 0x38
		[Nullable(0)]
		public Counter <>3__counter; //Field offset: 0x40
		[Nullable(0)]
		public MainExceptionProcessor <>4__this; //Field offset: 0x48
		private Nullable<Int32> parentId; //Field offset: 0x50
		public Nullable<Int32> <>3__parentId; //Field offset: 0x58
		[Nullable(0)]
		private string source; //Field offset: 0x60
		[Nullable(0)]
		public string <>3__source; //Field offset: 0x68
		[Nullable(0)]
		private Exception <ex>5__2; //Field offset: 0x70
		private int <id>5__3; //Field offset: 0x78
		[Nullable(0)]
		private AggregateException <aex>5__4; //Field offset: 0x80
		private int <i>5__5; //Field offset: 0x88
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<SentryException> <>7__wrap5; //Field offset: 0x90

		private override SentryException System.Collections.Generic.IEnumerator<Sentry.Protocol.SentryException>.Current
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
		public <WalkExceptions>d__12(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<SentryException> System.Collections.Generic.IEnumerable<Sentry.Protocol.SentryException>.GetEnumerator() { }

		[DebuggerHidden]
		private override SentryException System.Collections.Generic.IEnumerator<Sentry.Protocol.SentryException>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[NullableContext(0)]
	private class Counter
	{
		private int _value; //Field offset: 0x10

		public Counter() { }

		public int GetNextValue() { }

	}

	private readonly SentryOptions _options; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<ISentryStackTraceFactory> <SentryStackTraceFactoryAccessor>k__BackingField; //Field offset: 0x18

	internal Func<ISentryStackTraceFactory> SentryStackTraceFactoryAccessor
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public MainExceptionProcessor(SentryOptions options, Func<ISentryStackTraceFactory> sentryStackTraceFactoryAccessor) { }

	private SentryException BuildSentryException(Exception exception, int id, Nullable<Int32> parentId, string source) { }

	internal IReadOnlyList<SentryException> CreateSentryExceptions(Exception exception) { }

	[CompilerGenerated]
	internal Func<ISentryStackTraceFactory> get_SentryStackTraceFactoryAccessor() { }

	private static Mechanism GetMechanism(Exception exception, int id, Nullable<Int32> parentId, string source) { }

	private static void MoveExceptionDataToEvent(SentryEvent sentryEvent, IEnumerable<SentryException> sentryExceptions) { }

	public override void Process(Exception exception, SentryEvent sentryEvent) { }

	private IEnumerable<SentryException> WalkExceptions(Exception exception) { }

	[IteratorStateMachine(typeof(<WalkExceptions>d__12))]
	private IEnumerable<SentryException> WalkExceptions(Exception exception, Counter counter, Nullable<Int32> parentId, string source) { }

}

