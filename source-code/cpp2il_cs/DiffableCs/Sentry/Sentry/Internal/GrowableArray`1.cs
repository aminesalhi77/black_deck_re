namespace Sentry.Internal;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal struct GrowableArray : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
{
	[Nullable(0)]
	internal struct GrowableArrayEnumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int cur; //Field offset: 0x0
		private int end; //Field offset: 0x0
		private T[] array; //Field offset: 0x0

		public override T Current
		{
			 get { } //Length: 120
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 104
		}

		internal GrowableArrayEnumerator(GrowableArray<T> growableArray) { }

		public override void Dispose() { }

		public override T get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	private T[] array; //Field offset: 0x0
	private int arrayLength; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 8
	}

	public override T Item
	{
		 get { } //Length: 48
	}

	public override int get_Count() { }

	public override T get_Item(int index) { }

	public override IEnumerator<T> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public virtual string ToString() { }

}

