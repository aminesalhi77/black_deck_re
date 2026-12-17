using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackDeck;

public class CompositeReadOnlyCollection<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable where T : notnull
{
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__4 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		public CompositeReadOnlyCollection<T> _003C_003E4__this;

		private IReadOnlyCollection<T>[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private IEnumerator<T> _003C_003E7__wrap3;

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
		public _003CGetEnumerator_003Ed__4(int _003C_003E1__state)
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

	private readonly IReadOnlyCollection<T>[] _collections;

	public int Count => 0;

	public CompositeReadOnlyCollection(params IReadOnlyCollection<T>[] collections)
	{
	}

	[IteratorStateMachine(typeof(CompositeReadOnlyCollection<>._003CGetEnumerator_003Ed__4))]
	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
