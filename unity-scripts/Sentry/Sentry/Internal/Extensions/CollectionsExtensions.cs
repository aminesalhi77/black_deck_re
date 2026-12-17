using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Sentry.Internal.Extensions;

internal static class CollectionsExtensions
{
	[CompilerGenerated]
	private sealed class _003CWhereNotNullValue_003Ed__3<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable where TKey : notnull where TValue : notnull
	{
		private int _003C_003E1__state;

		private KeyValuePair<TKey, TValue> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<KeyValuePair<TKey, TValue?>> source;

		public IEnumerable<KeyValuePair<TKey, TValue?>> _003C_003E3__source;

		private IEnumerator<KeyValuePair<TKey, TValue?>> _003C_003E7__wrap1;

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
		public _003CWhereNotNullValue_003Ed__3(int _003C_003E1__state)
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
		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public static TValue GetOrCreate<TValue>(this ConcurrentDictionary<string, object> dictionary, string key) where TValue : class, new()
	{
		return null;
	}

	public static void TryCopyTo<TKey, TValue>(this IDictionary<TKey, TValue> from, IDictionary<TKey, TValue> to) where TKey : notnull where TValue : notnull
	{
	}

	internal static Dictionary<TKey, TValue> ToDict<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CWhereNotNullValue_003Ed__3<, >))]
	public static IEnumerable<KeyValuePair<TKey, TValue>> WhereNotNullValue<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue?>> source) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static IEnumerable<KeyValuePair<TKey, TValue>> Append<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> source, TKey key, TValue value) where TKey : notnull where TValue : notnull
	{
		return null;
	}

	public static IReadOnlyDictionary<TKey, TValue> AsReadOnly<TKey, TValue>(this IDictionary<TKey, TValue> dictionary) where TKey : notnull where TValue : notnull
	{
		return null;
	}
}
