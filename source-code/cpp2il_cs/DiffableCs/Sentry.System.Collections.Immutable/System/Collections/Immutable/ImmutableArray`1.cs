namespace System.Collections.Immutable;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DefaultMember("Item")]
[NonVersionable]
[Nullable(0)]
[NullableContext(1)]
internal struct ImmutableArray : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IEquatable<ImmutableArray`1<T>>, IList, ICollection, IImmutableArray, IStructuralComparable, IStructuralEquatable, IImmutableList<T>
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableArrayBuilderDebuggerProxy`1))]
	[DefaultMember("Item")]
	[Nullable(0)]
	internal sealed class Builder : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__50 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private T <>2__current; //Field offset: 0x0
			public Builder<T> <>4__this; //Field offset: 0x0
			private int <i>5__2; //Field offset: 0x0

			private override T System.Collections.Generic.IEnumerator<T>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 20
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 56
			}

			[DebuggerHidden]
			public <GetEnumerator>d__50(int <>1__state) { }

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

		private T[] _elements; //Field offset: 0x0
		private int _count; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 28
		}

		public override int Count
		{
			 get { } //Length: 8
			 set { } //Length: 296
		}

		public override T Item
		{
			 get { } //Length: 92
			 set { } //Length: 132
		}

		private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
		{
			private get { } //Length: 8
		}

		internal Builder(int capacity) { }

		public override void Add(T item) { }

		public override void Clear() { }

		public override bool Contains(T item) { }

		public override void CopyTo(T[] array, int index) { }

		private void EnsureCapacity(int capacity) { }

		public int get_Capacity() { }

		public override int get_Count() { }

		public override T get_Item(int index) { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__50))]
		public IEnumerator<T> GetEnumerator() { }

		public int IndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer) { }

		public override int IndexOf(T item) { }

		public override void Insert(int index, T item) { }

		public ImmutableArray<T> MoveToImmutable() { }

		public override bool Remove(T element) { }

		public override void RemoveAt(int index) { }

		public void set_Count(int value) { }

		public override void set_Item(int index, T value) { }

		private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private static void ThrowIndexOutOfRangeException() { }

	}

	[Nullable(0)]
	internal struct Enumerator
	{
		private readonly T[] _array; //Field offset: 0x0
		private int _index; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 52
		}

		internal Enumerator(T[] array) { }

		public T get_Current() { }

		public bool MoveNext() { }

	}

	private class EnumeratorObject : IEnumerator<T>, IEnumerator, IDisposable
	{
		private static readonly IEnumerator<T> s_EmptyEnumerator; //Field offset: 0x0
		private readonly T[] _array; //Field offset: 0x0
		private int _index; //Field offset: 0x0

		public override T Current
		{
			 get { } //Length: 100
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 64
		}

		private static EnumeratorObject() { }

		private EnumeratorObject(T[] array) { }

		internal static IEnumerator<T> Create(T[] array) { }

		public override void Dispose() { }

		public override T get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public static readonly ImmutableArray<T> Empty; //Field offset: 0x0
	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal T[] array; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public bool IsDefault
	{
		 get { } //Length: 16
	}

	public T Item
	{
		[NonVersionable]
		 get { } //Length: 48
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public int Length
	{
		[NonVersionable]
		 get { } //Length: 28
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override int System.Collections.Generic.ICollection<T>.Count
	{
		private get { } //Length: 140
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		private get { } //Length: 8
	}

	private override T System.Collections.Generic.IList<T>.Item
	{
		private get { } //Length: 144
		private set { } //Length: 52
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override int System.Collections.Generic.IReadOnlyCollection<T>.Count
	{
		private get { } //Length: 140
	}

	private override T System.Collections.Generic.IReadOnlyList<T>.Item
	{
		private get { } //Length: 144
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override int System.Collections.ICollection.Count
	{
		private get { } //Length: 140
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		private get { } //Length: 8
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override object System.Collections.ICollection.SyncRoot
	{
		private get { } //Length: 52
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override bool System.Collections.IList.IsFixedSize
	{
		private get { } //Length: 8
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override bool System.Collections.IList.IsReadOnly
	{
		private get { } //Length: 8
	}

	[Nullable(2)]
	private override object System.Collections.IList.Item
	{
		private get { } //Length: 184
		private set { } //Length: 52
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Nullable(2)]
	private override Array System.Collections.Immutable.IImmutableArray.Array
	{
		private get { } //Length: 8
	}

	private static ImmutableArray`1() { }

	internal ImmutableArray`1(T[] items) { }

	public ReadOnlySpan<T> AsSpan() { }

	public override bool Contains(T item) { }

	public override void CopyTo(T[] destination, int destinationIndex) { }

	[NonVersionable]
	public override bool Equals(ImmutableArray<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public bool get_IsDefault() { }

	[NonVersionable]
	public T get_Item(int index) { }

	[NonVersionable]
	public int get_Length() { }

	[NullableContext(0)]
	public Enumerator<T> GetEnumerator() { }

	public virtual int GetHashCode() { }

	public override int IndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer) { }

	public override int IndexOf(T item) { }

	private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private override void System.Collections.Generic.ICollection<T>.Clear() { }

	private override int System.Collections.Generic.ICollection<T>.get_Count() { }

	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override T System.Collections.Generic.IList<T>.get_Item(int index) { }

	private override void System.Collections.Generic.IList<T>.Insert(int index, T item) { }

	private override void System.Collections.Generic.IList<T>.RemoveAt(int index) { }

	private override void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }

	private override int System.Collections.Generic.IReadOnlyCollection<T>.get_Count() { }

	private override T System.Collections.Generic.IReadOnlyList<T>.get_Item(int index) { }

	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private override int System.Collections.ICollection.get_Count() { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override int System.Collections.IList.Add(object value) { }

	private override void System.Collections.IList.Clear() { }

	private override bool System.Collections.IList.Contains(object value) { }

	private override bool System.Collections.IList.get_IsFixedSize() { }

	private override bool System.Collections.IList.get_IsReadOnly() { }

	private override object System.Collections.IList.get_Item(int index) { }

	private override int System.Collections.IList.IndexOf(object value) { }

	private override void System.Collections.IList.Insert(int index, object value) { }

	private override void System.Collections.IList.Remove(object value) { }

	private override void System.Collections.IList.RemoveAt(int index) { }

	private override void System.Collections.IList.set_Item(int index, object value) { }

	private override Array System.Collections.Immutable.IImmutableArray.get_Array() { }

	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	private void ThrowInvalidOperationIfNotInitialized() { }

	internal void ThrowNullRefIfNotInitialized() { }

}

