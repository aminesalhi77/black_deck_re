namespace System.Runtime.InteropServices;

public static class MemoryMarshal
{
	[CompilerGenerated]
	private sealed class <ToEnumerable>d__14 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private ReadOnlyMemory<T> memory; //Field offset: 0x0
		public ReadOnlyMemory<T> <>3__memory; //Field offset: 0x0
		private int <i>5__2; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 40
		}

		[DebuggerHidden]
		public <ToEnumerable>d__14`1(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	public static Span<Byte> AsBytes(Span<T> span) { }

	public static ReadOnlySpan<Byte> AsBytes(ReadOnlySpan<T> span) { }

	public static Memory<T> AsMemory(ReadOnlyMemory<T> memory) { }

	public static ReadOnlySpan<T> CreateReadOnlySpan(ref T reference, int length) { }

	internal static T GetNonNullPinnableReference(Span<T> span) { }

	internal static T GetNonNullPinnableReference(ReadOnlySpan<T> span) { }

	public static T GetReference(Span<T> span) { }

	public static T GetReference(ReadOnlySpan<T> span) { }

	public static T Read(ReadOnlySpan<Byte> source) { }

	[IteratorStateMachine(typeof(<ToEnumerable>d__14`1))]
	public static IEnumerable<T> ToEnumerable(ReadOnlyMemory<T> memory) { }

	public static bool TryGetArray(ReadOnlyMemory<T> memory, out ArraySegment<T>& segment) { }

	public static bool TryWrite(Span<Byte> destination, ref T value) { }

	public static void Write(Span<Byte> destination, ref T value) { }

}

