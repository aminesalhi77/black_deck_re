using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackDeck.Data;

public sealed class DataListWrapperReadOnly<TSource, TTarget> : IReadOnlyList<TTarget>, IEnumerable<TTarget>, IEnumerable, IReadOnlyCollection<TTarget>, IDataWrapper where TSource : notnull where TTarget : notnull
{
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__6 : IEnumerator<TTarget>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TTarget _003C_003E2__current;

		public DataListWrapperReadOnly<TSource, TTarget> _003C_003E4__this;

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
		public _003CGetEnumerator_003Ed__6(int _003C_003E1__state)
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

	private readonly IReadOnlyList<TSource> _sourceList;

	public TTarget this[int index] => default;

	public int Count => 0;

	public DataListWrapperReadOnly(IReadOnlyList<TSource> sourceList)
	{
	}

	[IteratorStateMachine(typeof(DataListWrapperReadOnly<, >._003CGetEnumerator_003Ed__6))]
	public IEnumerator<TTarget> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
