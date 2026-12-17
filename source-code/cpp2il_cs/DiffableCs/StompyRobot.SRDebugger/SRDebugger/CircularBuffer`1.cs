namespace SRDebugger;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class CircularBuffer : IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__18 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		[Nullable(0)]
		public CircularBuffer<T> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		private ArraySegment<T>[] <>7__wrap1; //Field offset: 0x0
		private int <>7__wrap2; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ArraySegment<T> <segment>5__4; //Field offset: 0x0
		private int <i>5__5; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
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
		public <GetEnumerator>d__18(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly T[] _buffer; //Field offset: 0x0
	private int _end; //Field offset: 0x0
	private int _count; //Field offset: 0x0
	private int _start; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 28
	}

	public override int Count
	{
		 get { } //Length: 8
	}

	public bool IsEmpty
	{
		 get { } //Length: 16
	}

	public bool IsFull
	{
		 get { } //Length: 40
	}

	public override T Item
	{
		 get { } //Length: 360
		 set { } //Length: 364
	}

	public CircularBuffer`1(int capacity) { }

	public CircularBuffer`1(int capacity, T[] items) { }

	private ArraySegment<T> ArrayOne() { }

	private ArraySegment<T> ArrayTwo() { }

	public T Back() { }

	public void Clear() { }

	private void Decrement(ref int index) { }

	public T Front() { }

	public int get_Capacity() { }

	public override int get_Count() { }

	public bool get_IsEmpty() { }

	public bool get_IsFull() { }

	public override T get_Item(int index) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__18))]
	public override IEnumerator<T> GetEnumerator() { }

	private void Increment(ref int index) { }

	private int InternalIndex(int index) { }

	public void PopBack() { }

	public void PopFront() { }

	public void PushBack(T item) { }

	public void PushFront(T item) { }

	public void set_Item(int index, T value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void ThrowIfEmpty(string message = "Cannot access an empty buffer.") { }

	public T[] ToArray() { }

}

