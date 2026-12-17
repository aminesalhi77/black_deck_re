using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Text.Json;

internal class JsonPropertyDictionary<T> where T : class
{
	private sealed class KeyCollection : ICollection<string>, IEnumerable<string>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public KeyCollection _003C_003E4__this;

			private IEnumerator<KeyValuePair<string, T>> _003C_003E7__wrap1;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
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
			public _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__6(int _003C_003E1__state)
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
		private sealed class _003CGetEnumerator_003Ed__11 : IEnumerator<string>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private string _003C_003E2__current;

			public KeyCollection _003C_003E4__this;

			private IEnumerator<KeyValuePair<string, T>> _003C_003E7__wrap1;

			string IEnumerator<string>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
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
			public _003CGetEnumerator_003Ed__11(int _003C_003E1__state)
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

		private readonly JsonPropertyDictionary<T> _parent;

		public int Count => 0;

		public bool IsReadOnly => false;

		public KeyCollection(JsonPropertyDictionary<T> jsonObject)
		{
		}

		[IteratorStateMachine(typeof(JsonPropertyDictionary<>.KeyCollection._003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__6))]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Add(string propertyName)
		{
		}

		public void Clear()
		{
		}

		public bool Contains(string propertyName)
		{
			return false;
		}

		public void CopyTo(string[] propertyNameArray, int index)
		{
		}

		[IteratorStateMachine(typeof(JsonPropertyDictionary<>.KeyCollection._003CGetEnumerator_003Ed__11))]
		public IEnumerator<string> GetEnumerator()
		{
			return null;
		}

		bool ICollection<string>.Remove(string propertyName)
		{
			return false;
		}
	}

	private sealed class ValueCollection : ICollection<T>, IEnumerable<T>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ValueCollection _003C_003E4__this;

			private IEnumerator<KeyValuePair<string, T>> _003C_003E7__wrap1;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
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
			public _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__6(int _003C_003E1__state)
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
		private sealed class _003CGetEnumerator_003Ed__11 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private T _003C_003E2__current;

			public ValueCollection _003C_003E4__this;

			private IEnumerator<KeyValuePair<string, T>> _003C_003E7__wrap1;

			T IEnumerator<T>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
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
			public _003CGetEnumerator_003Ed__11(int _003C_003E1__state)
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

		private readonly JsonPropertyDictionary<T> _parent;

		public int Count => 0;

		public bool IsReadOnly => false;

		public ValueCollection(JsonPropertyDictionary<T> jsonObject)
		{
		}

		[IteratorStateMachine(typeof(JsonPropertyDictionary<>.ValueCollection._003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__6))]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Add(T jsonNode)
		{
		}

		public void Clear()
		{
		}

		public bool Contains(T jsonNode)
		{
			return false;
		}

		public void CopyTo(T[] nodeArray, int index)
		{
		}

		[IteratorStateMachine(typeof(JsonPropertyDictionary<>.ValueCollection._003CGetEnumerator_003Ed__11))]
		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		bool ICollection<T>.Remove(T node)
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__18 : IEnumerator<KeyValuePair<string, T>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, T> _003C_003E2__current;

		public JsonPropertyDictionary<T> _003C_003E4__this;

		private List<KeyValuePair<string, T>>.Enumerator _003C_003E7__wrap1;

		KeyValuePair<string, T> IEnumerator<KeyValuePair<string, T>>.Current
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
		public _003CGetEnumerator_003Ed__18(int _003C_003E1__state)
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

	private Dictionary<string, T> _propertyDictionary;

	private readonly List<KeyValuePair<string, T>> _propertyList;

	private StringComparer _stringComparer;

	private KeyCollection _keyCollection;

	private ValueCollection _valueCollection;

	public List<KeyValuePair<string, T>> List => null;

	public int Count => 0;

	public ICollection<string> Keys => null;

	public ICollection<T> Values => null;

	public bool IsReadOnly { get; }

	public T this[string propertyName]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public JsonPropertyDictionary(bool caseInsensitive)
	{
	}

	public JsonPropertyDictionary(bool caseInsensitive, int capacity)
	{
	}

	public void Add(string propertyName, T value)
	{
	}

	public void Add(KeyValuePair<string, T> property)
	{
	}

	public bool TryAdd(string propertyName, T value)
	{
		return false;
	}

	public void Clear()
	{
	}

	public bool ContainsKey(string propertyName)
	{
		return false;
	}

	public bool Contains(KeyValuePair<string, T> item)
	{
		return false;
	}

	public void CopyTo(KeyValuePair<string, T>[] array, int index)
	{
	}

	[IteratorStateMachine(typeof(JsonPropertyDictionary<>._003CGetEnumerator_003Ed__18))]
	public IEnumerator<KeyValuePair<string, T>> GetEnumerator()
	{
		return null;
	}

	public bool TryGetValue(string propertyName, out T value)
	{
		value = null;
		return false;
	}

	public T SetValue(string propertyName, T value, Action assignParent = null)
	{
		return null;
	}

	private void AddValue(string propertyName, T value)
	{
	}

	private bool TryAddValue(string propertyName, T value)
	{
		return false;
	}

	private void CreateDictionaryIfThresholdMet()
	{
	}

	private bool ContainsValue(T value)
	{
		return false;
	}

	private bool ContainsProperty(string propertyName)
	{
		return false;
	}

	private int FindValueIndex(string propertyName)
	{
		return 0;
	}

	public bool TryGetPropertyValue(string propertyName, out T value)
	{
		value = null;
		return false;
	}

	public bool TryRemoveProperty(string propertyName, out T existing)
	{
		existing = null;
		return false;
	}

	public ICollection<string> GetKeyCollection()
	{
		return null;
	}

	public ICollection<T> GetValueCollection()
	{
		return null;
	}
}
