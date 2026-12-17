using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Concurrent;

[Serializable]
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IProducerConsumerCollectionDebugView<>))]
public class ConcurrentStack<T> : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
{
	[Serializable]
	private class Node
	{
		internal readonly T _value;

		internal Node _next;

		internal Node(T value)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__35 : IEnumerator<T>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		public Node head;

		private Node _003Ccurrent_003E5__2;

		T IEnumerator<T>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetEnumerator_003Ed__35(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	private Node _head;

	public int Count => 0;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => null;

	void ICollection.CopyTo(Array array, int index)
	{
	}

	public void Push(T item)
	{
	}

	private void PushCore(Node head, Node tail)
	{
	}

	public bool TryPop(out T result)
	{
		result = default;
		return false;
	}

	private bool TryPopCore(out T result)
	{
		result = default;
		return false;
	}

	private int TryPopCore(int count, out Node poppedHead)
	{
		poppedHead = null;
		return 0;
	}

	private List<T> ToList()
	{
		return null;
	}

	private List<T> ToList(Node curr)
	{
		return null;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	[IteratorStateMachine(typeof(ConcurrentStack<>._003CGetEnumerator_003Ed__35))]
	private IEnumerator<T> GetEnumerator(Node head)
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
