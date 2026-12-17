namespace UnityEngine.Localization.SmartFormat.Utilities;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class TimeSpanFormatOptionsConverter
{
	[CompilerGenerated]
	private sealed class <AllFlags>d__3 : IEnumerable<TimeSpanFormatOptions>, IEnumerable, IEnumerator<TimeSpanFormatOptions>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private TimeSpanFormatOptions <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		private TimeSpanFormatOptions timeSpanFormatOptions; //Field offset: 0x1C
		public TimeSpanFormatOptions <>3__timeSpanFormatOptions; //Field offset: 0x20
		private uint <value>5__2; //Field offset: 0x24

		private override TimeSpanFormatOptions System.Collections.Generic.IEnumerator<UnityEngine.Localization.SmartFormat.Utilities.TimeSpanFormatOptions>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <AllFlags>d__3(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TimeSpanFormatOptions> System.Collections.Generic.IEnumerable<UnityEngine.Localization.SmartFormat.Utilities.TimeSpanFormatOptions>.GetEnumerator() { }

		[DebuggerHidden]
		private override TimeSpanFormatOptions System.Collections.Generic.IEnumerator<UnityEngine.Localization.SmartFormat.Utilities.TimeSpanFormatOptions>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static readonly Regex parser; //Field offset: 0x0

	private static TimeSpanFormatOptionsConverter() { }

	[Extension]
	[IteratorStateMachine(typeof(<AllFlags>d__3))]
	public static IEnumerable<TimeSpanFormatOptions> AllFlags(TimeSpanFormatOptions timeSpanFormatOptions) { }

	[Extension]
	public static TimeSpanFormatOptions Mask(TimeSpanFormatOptions timeSpanFormatOptions, TimeSpanFormatOptions mask) { }

	[Extension]
	public static TimeSpanFormatOptions Merge(TimeSpanFormatOptions left, TimeSpanFormatOptions right) { }

	public static TimeSpanFormatOptions Parse(string formatOptionsString) { }

}

