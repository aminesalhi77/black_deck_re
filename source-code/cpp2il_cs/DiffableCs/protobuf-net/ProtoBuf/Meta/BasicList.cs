namespace ProtoBuf.Meta;

[DefaultMember("Item")]
internal class BasicList : IEnumerable
{
	[DefaultMember("Item")]
	public sealed class Node
	{
		private readonly Object[] data; //Field offset: 0x10
		private int length; //Field offset: 0x18

		public object Item
		{
			 get { } //Length: 136
			 set { } //Length: 192
		}

		public int Length
		{
			 get { } //Length: 8
		}

		internal Node(Object[] data, int length) { }

		public Node Append(object value) { }

		internal void Clear() { }

		internal void CopyTo(Array array, int offset) { }

		public object get_Item(int index) { }

		public int get_Length() { }

		internal int IndexOfReference(object instance) { }

		public void RemoveLastWithMutate() { }

		public void set_Item(int index, object value) { }

	}

	internal struct NodeEnumerator : IEnumerator
	{
		private int position; //Field offset: 0x0
		private readonly Node node; //Field offset: 0x8

		public override object Current
		{
			 get { } //Length: 32
		}

		internal NodeEnumerator(Node node) { }

		public override object get_Current() { }

		public override bool MoveNext() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	private static readonly Node nil; //Field offset: 0x0
	protected Node head; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 28
	}

	public object Item
	{
		 get { } //Length: 24
	}

	private static BasicList() { }

	public BasicList() { }

	public int Add(object value) { }

	internal bool Contains(object value) { }

	public void CopyTo(Array array, int offset) { }

	public int get_Count() { }

	public object get_Item(int index) { }

	public NodeEnumerator GetEnumerator() { }

	internal int IndexOfReference(object instance) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

