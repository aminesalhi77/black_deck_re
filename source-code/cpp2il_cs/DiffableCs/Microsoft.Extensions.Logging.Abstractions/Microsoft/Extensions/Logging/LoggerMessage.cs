namespace Microsoft.Extensions.Logging;

[Nullable(0)]
[NullableContext(2)]
public static class LoggerMessage
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public LogLevel logLevel; //Field offset: 0x0
		public EventId eventId; //Field offset: 0x0
		public LogValuesFormatter formatter; //Field offset: 0x0

		public <>c__DisplayClass10_0`1() { }

		internal void <Define>b__1(ILogger logger, T1 arg1, Exception exception) { }

		internal void <Define>g__Log|0(ILogger logger, T1 arg1, Exception exception) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public LogLevel logLevel; //Field offset: 0x0
		public EventId eventId; //Field offset: 0x0
		public LogValuesFormatter formatter; //Field offset: 0x0

		public <>c__DisplayClass12_0`2() { }

		internal void <Define>b__1(ILogger logger, T1 arg1, T2 arg2, Exception exception) { }

		internal void <Define>g__Log|0(ILogger logger, T1 arg1, T2 arg2, Exception exception) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public LogLevel logLevel; //Field offset: 0x0
		public EventId eventId; //Field offset: 0x0
		public LogValuesFormatter formatter; //Field offset: 0x0

		public <>c__DisplayClass14_0`3() { }

		internal void <Define>b__1(ILogger logger, T1 arg1, T2 arg2, T3 arg3, Exception exception) { }

		internal void <Define>g__Log|0(ILogger logger, T1 arg1, T2 arg2, T3 arg3, Exception exception) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public LogLevel logLevel; //Field offset: 0x10
		public EventId eventId; //Field offset: 0x18
		public LogValuesFormatter formatter; //Field offset: 0x28

		public <>c__DisplayClass8_0() { }

		internal void <Define>b__1(ILogger logger, Exception exception) { }

		internal void <Define>g__Log|0(ILogger logger, Exception exception) { }

	}

	[DefaultMember("Item")]
	[IsReadOnly]
	private struct LogValues : IReadOnlyList<KeyValuePair`2<String, Object>>, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<String, Object>>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal string <.cctor>b__11_0(LogValues state, Exception exception) { }

		}

		[CompilerGenerated]
		private sealed class <GetEnumerator>d__7 : IEnumerator<KeyValuePair`2<String, Object>>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private KeyValuePair<String, Object> <>2__current; //Field offset: 0x18
			public LogValues <>4__this; //Field offset: 0x28

			private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 12
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 92
			}

			[DebuggerHidden]
			public <GetEnumerator>d__7(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		public static readonly Func<LogValues, Exception, String> Callback; //Field offset: 0x0
		private readonly LogValuesFormatter _formatter; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 8
		}

		public override KeyValuePair<String, Object> Item
		{
			 get { } //Length: 212
		}

		private static LogValues() { }

		public LogValues(LogValuesFormatter formatter) { }

		public override int get_Count() { }

		public override KeyValuePair<String, Object> get_Item(int index) { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__7))]
		public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public virtual string ToString() { }

	}

	[DefaultMember("Item")]
	[IsReadOnly]
	private struct LogValues : IReadOnlyList<KeyValuePair`2<String, Object>>, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<String, Object>>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<T0> <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal string <.cctor>b__12_0(LogValues<T0> state, Exception exception) { }

		}

		[CompilerGenerated]
		private sealed class <GetEnumerator>d__8 : IEnumerator<KeyValuePair`2<String, Object>>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private KeyValuePair<String, Object> <>2__current; //Field offset: 0x0
			public LogValues<T0> <>4__this; //Field offset: 0x0
			private int <i>5__2; //Field offset: 0x0

			private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 12
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 92
			}

			[DebuggerHidden]
			public <GetEnumerator>d__8(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		public static readonly Func<LogValues`1<T0>, Exception, String> Callback; //Field offset: 0x0
		private readonly LogValuesFormatter _formatter; //Field offset: 0x0
		private readonly T0 _value0; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 8
		}

		public override KeyValuePair<String, Object> Item
		{
			 get { } //Length: 352
		}

		private static LogValues`1() { }

		public LogValues`1(LogValuesFormatter formatter, T0 value0) { }

		public override int get_Count() { }

		public override KeyValuePair<String, Object> get_Item(int index) { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__8))]
		public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public virtual string ToString() { }

	}

	[DefaultMember("Item")]
	[IsReadOnly]
	private struct LogValues : IReadOnlyList<KeyValuePair`2<String, Object>>, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<String, Object>>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<T0, T1> <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal string <.cctor>b__13_0(LogValues<T0, T1> state, Exception exception) { }

		}

		[CompilerGenerated]
		private sealed class <GetEnumerator>d__9 : IEnumerator<KeyValuePair`2<String, Object>>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private KeyValuePair<String, Object> <>2__current; //Field offset: 0x0
			public LogValues<T0, T1> <>4__this; //Field offset: 0x0
			private int <i>5__2; //Field offset: 0x0

			private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 12
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 92
			}

			[DebuggerHidden]
			public <GetEnumerator>d__9(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		public static readonly Func<LogValues`2<T0, T1>, Exception, String> Callback; //Field offset: 0x0
		private readonly LogValuesFormatter _formatter; //Field offset: 0x0
		private readonly T0 _value0; //Field offset: 0x0
		private readonly T1 _value1; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 8
		}

		public override KeyValuePair<String, Object> Item
		{
			 get { } //Length: 444
		}

		private static LogValues`2() { }

		public LogValues`2(LogValuesFormatter formatter, T0 value0, T1 value1) { }

		public override int get_Count() { }

		public override KeyValuePair<String, Object> get_Item(int index) { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__9))]
		public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public virtual string ToString() { }

	}

	[DefaultMember("Item")]
	[IsReadOnly]
	private struct LogValues : IReadOnlyList<KeyValuePair`2<String, Object>>, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<String, Object>>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<T0, T1, T2> <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal string <.cctor>b__14_0(LogValues<T0, T1, T2> state, Exception exception) { }

		}

		[CompilerGenerated]
		private sealed class <GetEnumerator>d__11 : IEnumerator<KeyValuePair`2<String, Object>>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private KeyValuePair<String, Object> <>2__current; //Field offset: 0x0
			public LogValues<T0, T1, T2> <>4__this; //Field offset: 0x0
			private int <i>5__2; //Field offset: 0x0

			private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 12
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 92
			}

			[DebuggerHidden]
			public <GetEnumerator>d__11(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		public static readonly Func<LogValues`3<T0, T1, T2>, Exception, String> Callback; //Field offset: 0x0
		private readonly LogValuesFormatter _formatter; //Field offset: 0x0
		private readonly T0 _value0; //Field offset: 0x0
		private readonly T1 _value1; //Field offset: 0x0
		private readonly T2 _value2; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 8
		}

		public override KeyValuePair<String, Object> Item
		{
			 get { } //Length: 544
		}

		private static LogValues`3() { }

		public LogValues`3(LogValuesFormatter formatter, T0 value0, T1 value1, T2 value2) { }

		public override int get_Count() { }

		public override KeyValuePair<String, Object> get_Item(int index) { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__11))]
		public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public virtual string ToString() { }

	}


	private static LogValuesFormatter CreateLogValuesFormatter(string formatString, int expectedNamedParameterCount) { }

	[NullableContext(1)]
	public static Action<ILogger, Exception> Define(LogLevel logLevel, EventId eventId, string formatString, LogDefineOptions options) { }

	public static Action<ILogger, T1, Exception> Define(LogLevel logLevel, EventId eventId, string formatString, LogDefineOptions options) { }

	public static Action<ILogger, T1, T2, Exception> Define(LogLevel logLevel, EventId eventId, string formatString, LogDefineOptions options) { }

	public static Action<ILogger, T1, T2, T3, Exception> Define(LogLevel logLevel, EventId eventId, string formatString, LogDefineOptions options) { }

}

