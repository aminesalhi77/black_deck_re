using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Grpc.Core;

[DebuggerDisplay("{DebuggerToString(),nq}")]
[DebuggerTypeProxy(typeof(MetadataDebugView))]
public sealed class Metadata : IList<Metadata.Entry>, ICollection<Metadata.Entry>, IEnumerable<Metadata.Entry>, IEnumerable
{
	public class Entry
	{
		private readonly string key;

		private readonly string? value;

		private readonly byte[]? valueBytes;

		private static readonly byte[] EmptyByteArray;

		public string Key => null;

		public byte[] ValueBytes => null;

		public string Value => null;

		public bool IsBinary => false;

		public Entry(string key, byte[] valueBytes)
		{
		}

		public Entry(string key, string value)
		{
		}

		public override string ToString()
		{
			return null;
		}

		internal bool KeyEqualsIgnoreCase(string key)
		{
			return false;
		}

		private static string NormalizeKey(string key)
		{
			return null;
		}

		private static bool IsValidKey(string input, out bool isLowercase)
		{
			isLowercase = default;
			return false;
		}

		private static bool HasBinaryHeaderSuffix(string key)
		{
			return false;
		}
	}

	private sealed class MetadataDebugView
	{
	}

	public static readonly Metadata Empty;

	private static readonly Encoding EncodingASCII;

	private readonly List<Entry> entries;

	private bool readOnly;

	public Entry this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int Count => 0;

	public bool IsReadOnly => false;

	internal Metadata Freeze()
	{
		return null;
	}

	public Entry Get(string key)
	{
		return null;
	}

	public string GetValue(string key)
	{
		return null;
	}

	public void Add(string key, string value)
	{
	}

	public void Add(string key, byte[] valueBytes)
	{
	}

	public int IndexOf(Entry item)
	{
		return 0;
	}

	public void Insert(int index, Entry item)
	{
	}

	public void RemoveAt(int index)
	{
	}

	public void Add(Entry item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(Entry item)
	{
		return false;
	}

	public void CopyTo(Entry[] array, int arrayIndex)
	{
	}

	public bool Remove(Entry item)
	{
		return false;
	}

	public IEnumerator<Entry> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	private void CheckWriteable()
	{
	}
}
