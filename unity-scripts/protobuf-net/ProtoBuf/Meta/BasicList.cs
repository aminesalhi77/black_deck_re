using System;
using System.Collections;

namespace ProtoBuf.Meta;

internal class BasicList : IEnumerable
{
	public struct NodeEnumerator : IEnumerator
	{
		private int position = 0;

		private readonly Node node = null;

		public object Current => null;

		internal NodeEnumerator(Node node)
		{
		}

		void IEnumerator.Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	internal sealed class Node
	{
		private readonly object[] data;

		private int length;

		public object this[int index]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int Length => 0;

		internal Node(object[] data, int length)
		{
		}

		public void RemoveLastWithMutate()
		{
		}

		public Node Append(object value)
		{
			return null;
		}

		internal int IndexOfReference(object instance)
		{
			return 0;
		}

		internal void CopyTo(Array array, int offset)
		{
		}

		internal void Clear()
		{
		}
	}

	private static readonly Node nil;

	protected Node head;

	public object this[int index] => null;

	public int Count => 0;

	public void CopyTo(Array array, int offset)
	{
	}

	public int Add(object value)
	{
		return 0;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public NodeEnumerator GetEnumerator()
	{
		return default;
	}

	internal int IndexOfReference(object instance)
	{
		return 0;
	}

	internal bool Contains(object value)
	{
		return false;
	}
}
