using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Net.Http.Headers;

public abstract class HttpHeaders : IEnumerable<KeyValuePair<string, IEnumerable<string>>>, IEnumerable
{
	private class HeaderBucket
	{
		public object Parsed;

		private List<string> values;

		public readonly Func<object, string> CustomToString;

		public bool HasStringValues => false;

		public List<string> Values
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public HeaderBucket(object parsed, Func<object, string> converter)
		{
		}

		public string ParsedToString()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__19 : IEnumerator<KeyValuePair<string, IEnumerable<string>>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, IEnumerable<string>> _003C_003E2__current;

		public HttpHeaders _003C_003E4__this;

		private Dictionary<string, HeaderBucket>.Enumerator _003C_003E7__wrap1;

		KeyValuePair<string, IEnumerable<string>> IEnumerator<KeyValuePair<string, IEnumerable<string>>>.Current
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
		public _003CGetEnumerator_003Ed__19(int _003C_003E1__state)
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

	private static readonly Dictionary<string, HeaderInfo> known_headers;

	private readonly Dictionary<string, HeaderBucket> headers;

	private readonly HttpHeaderKind HeaderKind;

	internal bool? connectionclose;

	internal bool? transferEncodingChunked;

	static HttpHeaders()
	{
	}

	protected HttpHeaders()
	{
	}

	internal HttpHeaders(HttpHeaderKind headerKind)
	{
	}

	public void Add(string name, string value)
	{
	}

	public void Add(string name, IEnumerable<string> values)
	{
	}

	private bool AddInternal(string name, IEnumerable<string> values, HeaderInfo headerInfo, bool ignoreInvalid)
	{
		return false;
	}

	public bool TryAddWithoutValidation(string name, string value)
	{
		return false;
	}

	public bool TryAddWithoutValidation(string name, IEnumerable<string> values)
	{
		return false;
	}

	private HeaderInfo CheckName(string name)
	{
		return null;
	}

	private bool TryCheckName(string name, out HeaderInfo headerInfo)
	{
		headerInfo = null;
		return false;
	}

	[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__19))]
	public IEnumerator<KeyValuePair<string, IEnumerable<string>>> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public bool Remove(string name)
	{
		return false;
	}

	public bool TryGetValues(string name, out IEnumerable<string> values)
	{
		values = null;
		return false;
	}

	internal static string GetSingleHeaderString(string key, IEnumerable<string> values)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	internal void AddOrRemove<T>(string name, T value, Func<object, string> converter = null) where T : class
	{
	}

	private List<string> GetAllHeaderValues(HeaderBucket bucket, HeaderInfo headerInfo)
	{
		return null;
	}

	internal static HttpHeaderKind GetKnownHeaderKind(string name)
	{
		return HttpHeaderKind.None;
	}

	internal T GetValue<T>(string name)
	{
		return default;
	}

	internal HttpHeaderValueCollection<T> GetValues<T>(string name) where T : class
	{
		return null;
	}

	internal void SetValue<T>(string name, T value, Func<object, string> toStringConverter = null)
	{
	}
}
