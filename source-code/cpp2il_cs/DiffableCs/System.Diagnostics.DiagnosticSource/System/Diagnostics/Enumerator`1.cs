namespace System.Diagnostics;

internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
{
	private DiagNode<T> _nextNode; //Field offset: 0x0
	[AllowNull]
	[MaybeNull]
	private T _currentItem; //Field offset: 0x0

	public override T Current
	{
		 get { } //Length: 12
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 112
	}

	public Enumerator`1(DiagNode<T> head) { }

	public override void Dispose() { }

	public override T get_Current() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	private override object System.Collections.IEnumerator.get_Current() { }

}

