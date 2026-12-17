using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackDeck.Data;

public sealed class DataDictionaryWrapperRead<TKeySource, TValueSource, TKey, TValue> : IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDataWrapper where TKeySource : notnull where TValueSource : notnull where TKey : notnull where TValue : notnull
{
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__2 : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private KeyValuePair<TKey, TValue> _003C_003E2__current;

		public DataDictionaryWrapperRead<TKeySource, TValueSource, TKey, TValue> _003C_003E4__this;

		private IEnumerator<KeyValuePair<TKeySource, TValueSource>> _003C_003E7__wrap1;

		KeyValuePair<TKey, TValue> IEnumerator<KeyValuePair<TKey, TValue>>.Current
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
		public _003CGetEnumerator_003Ed__2(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003Cget_Keys_003Ed__11 : IEnumerable<TKey>, IEnumerable, IEnumerator<TKey>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TKey _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public DataDictionaryWrapperRead<TKeySource, TValueSource, TKey, TValue> _003C_003E4__this;

		private IEnumerator<TKeySource> _003C_003E7__wrap1;

		TKey IEnumerator<TKey>.Current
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
		public _003Cget_Keys_003Ed__11(int _003C_003E1__state)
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

		[DebuggerHidden]
		IEnumerator<TKey> IEnumerable<TKey>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003Cget_Values_003Ed__13 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TValue _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public DataDictionaryWrapperRead<TKeySource, TValueSource, TKey, TValue> _003C_003E4__this;

		private IEnumerator<TValueSource> _003C_003E7__wrap1;

		TValue IEnumerator<TValue>.Current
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
		public _003Cget_Values_003Ed__13(int _003C_003E1__state)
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

		[DebuggerHidden]
		IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private readonly IReadOnlyDictionary<TKeySource, TValueSource> _source;

	public int Count => 0;

	public TValue this[TKey key] => default;

	public IEnumerable<TKey> Keys
	{
		[IteratorStateMachine(typeof(DataDictionaryWrapperRead<, , , >._003Cget_Keys_003Ed__11))]
		get
		{
			return null;
		}
	}

	public IEnumerable<TValue> Values
	{
		[IteratorStateMachine(typeof(DataDictionaryWrapperRead<, , , >._003Cget_Values_003Ed__13))]
		get
		{
			return null;
		}
	}

	public DataDictionaryWrapperRead(IReadOnlyDictionary<TKeySource, TValueSource> source)
	{
	}

	[IteratorStateMachine(typeof(DataDictionaryWrapperRead<, , , >._003CGetEnumerator_003Ed__2))]
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		value = default;
		return false;
	}
}
