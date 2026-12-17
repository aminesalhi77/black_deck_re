namespace UnityEngine.ResourceManagement.Util;

[Nullable(0)]
[NullableContext(1)]
public class LinkedListNodeCache
{
	private int m_NodesCreated; //Field offset: 0x0
	private LinkedList<T> m_NodeCache; //Field offset: 0x0

	internal int CachedNodeCount
	{
		internal get { } //Length: 24
		internal set { } //Length: 256
	}

	internal int CreatedNodeCount
	{
		internal get { } //Length: 8
	}

	public LinkedListNodeCache`1() { }

	public LinkedListNode<T> Acquire(T val) { }

	internal int get_CachedNodeCount() { }

	internal int get_CreatedNodeCount() { }

	public void Release(LinkedListNode<T> node) { }

	internal void set_CachedNodeCount(int value) { }

}

