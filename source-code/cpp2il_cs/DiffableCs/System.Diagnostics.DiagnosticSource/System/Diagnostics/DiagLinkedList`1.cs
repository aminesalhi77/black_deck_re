namespace System.Diagnostics;

internal sealed class DiagLinkedList : IEnumerable<T>, IEnumerable
{
	private DiagNode<T> _first; //Field offset: 0x0
	private DiagNode<T> _last; //Field offset: 0x0

	public DiagLinkedList`1(IEnumerator<T> e) { }

	public Enumerator<T> GetEnumerator() { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

