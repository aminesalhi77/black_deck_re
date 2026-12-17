namespace SRF;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class SRList : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__15 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		[Nullable(0)]
		public SRList<T> <>4__this; //Field offset: 0x0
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
		public <GetEnumerator>d__15(int <>1__state) { }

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

	[SerializeField]
	private T[] _buffer; //Field offset: 0x0
	[SerializeField]
	private int _count; //Field offset: 0x0
	private EqualityComparer<T> _equalityComparer; //Field offset: 0x0
	private ReadOnlyCollection<T> _readOnlyWrapper; //Field offset: 0x0

	public private T[] Buffer
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public private override int Count
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private EqualityComparer<T> EqualityComparer
	{
		private get { } //Length: 60
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public override T Item
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	public SRList`1() { }

	public SRList`1(int capacity) { }

	public SRList`1(IEnumerable<T> source) { }

	public override void Add(T item) { }

	public void AddRange(IEnumerable<T> range) { }

	public ReadOnlyCollection<T> AsReadOnly() { }

	public void Clean() { }

	public void Clear(bool clean) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	private void Expand() { }

	public T[] get_Buffer() { }

	public override int get_Count() { }

	private EqualityComparer<T> get_EqualityComparer() { }

	public override bool get_IsReadOnly() { }

	public override T get_Item(int index) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__15))]
	public override IEnumerator<T> GetEnumerator() { }

	public override int IndexOf(T item) { }

	public override void Insert(int index, T item) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public override bool Remove(T item) { }

	public override void RemoveAt(int index) { }

	private void set_Buffer(T[] value) { }

	private void set_Count(int value) { }

	public override void set_Item(int index, T value) { }

	public void Sort(Comparison<T> comparer) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public void Trim() { }

}

