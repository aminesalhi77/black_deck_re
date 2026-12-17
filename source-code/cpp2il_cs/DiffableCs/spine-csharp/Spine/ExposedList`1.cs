namespace Spine;

[DebuggerDisplay("Count={Count}")]
[Nullable(0)]
[NullableContext(1)]
public class ExposedList : IEnumerable<T>, IEnumerable
{
	[Nullable(0)]
	internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private ExposedList<T> l; //Field offset: 0x0
		private int next; //Field offset: 0x0
		private int ver; //Field offset: 0x0
		private T current; //Field offset: 0x0

		public override T Current
		{
			 get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 160
		}

		internal Enumerator(ExposedList<T> l) { }

		public override void Dispose() { }

		public override T get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

		private void VerifyState() { }

	}

	private const int DefaultCapacity = 4; //Field offset: 0x0
	private static readonly T[] EmptyArray; //Field offset: 0x0
	public T[] Items; //Field offset: 0x0
	public int Count; //Field offset: 0x0
	private int version; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private static ExposedList`1() { }

	public ExposedList`1() { }

	public ExposedList`1(int capacity) { }

	public void Add(T item) { }

	public void Clear(bool clearArray = true) { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array) { }

	public void EnsureCapacity(int min) { }

	public int get_Capacity() { }

	[NullableContext(0)]
	public Enumerator<T> GetEnumerator() { }

	public void GrowIfNeeded(int addedCount) { }

	public int IndexOf(T item) { }

	public void RemoveAt(int index) { }

	public ExposedList<T> Resize(int newSize) { }

	public void set_Capacity(int value) { }

	private void Shift(int start, int delta) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

	public void TrimExcess() { }

}

