using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackDeck.Data;

[Serializable]
public sealed class DataDictionaryWrapper<TKeySource, TValueSource, TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDataWrapper where TKeySource : notnull where TValueSource : notnull where TKey : notnull where TValue : notnull
{
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__2 : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private KeyValuePair<TKey, TValue> _003C_003E2__current;

		public DataDictionaryWrapper<TKeySource, TValueSource, TKey, TValue> _003C_003E4__this;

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

	private readonly IDictionary<TKeySource, TValueSource> _source;

	private readonly List<TKey> _keysCache;

	private readonly List<TValue> _valuesCache;

	public int Count => 0;

	public bool IsReadOnly => false;

	public TValue this[TKey key]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public ICollection<TKey> Keys => null;

	public ICollection<TValue> Values => null;

	public DataDictionaryWrapper(IDictionary<TKeySource, TValueSource> source)
	{
	}

	[IteratorStateMachine(typeof(DataDictionaryWrapper<, , , >._003CGetEnumerator_003Ed__2))]
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return false;
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		return false;
	}

	public void Add(TKey key, TValue value)
	{
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public bool Remove(TKey key)
	{
		return false;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		value = default;
		return false;
	}
}
