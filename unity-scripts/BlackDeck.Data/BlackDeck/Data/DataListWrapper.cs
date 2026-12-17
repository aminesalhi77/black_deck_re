using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackDeck.Data;

[Serializable]
public sealed class DataListWrapper<TSource, TTarget> : IList<TTarget>, ICollection<TTarget>, IEnumerable<TTarget>, IEnumerable, IDataWrapper where TSource : notnull where TTarget : notnull
{
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__17 : IEnumerator<TTarget>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TTarget _003C_003E2__current;

		public DataListWrapper<TSource, TTarget> _003C_003E4__this;

		private IEnumerator<TSource> _003C_003E7__wrap1;

		TTarget IEnumerator<TTarget>.Current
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
		public _003CGetEnumerator_003Ed__17(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	private readonly IList<TSource> _sourceList;

	public TTarget this[int index]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public int Count => 0;

	public bool IsReadOnly => false;

	public DataListWrapper(IList<TSource> sourceList)
	{
	}

	public int IndexOf(TTarget item)
	{
		return 0;
	}

	public void Insert(int index, TTarget item)
	{
	}

	public void RemoveAt(int index)
	{
	}

	public void Add(TTarget item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(TTarget item)
	{
		return false;
	}

	public void CopyTo(TTarget[] array, int arrayIndex)
	{
	}

	public bool Remove(TTarget item)
	{
		return false;
	}

	[IteratorStateMachine(typeof(DataListWrapper<, >._003CGetEnumerator_003Ed__17))]
	public IEnumerator<TTarget> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
