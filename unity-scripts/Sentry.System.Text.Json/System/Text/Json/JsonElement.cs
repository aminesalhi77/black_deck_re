using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

namespace System.Text.Json;

[DefaultMember("Item")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal readonly struct JsonElement
{
	[DebuggerDisplay("{Current,nq}")]
	public struct ArrayEnumerator : IEnumerable<JsonElement>, IEnumerable, IEnumerator<JsonElement>, IEnumerator, IDisposable
	{
		private readonly JsonElement _target = default;

		private int _curIdx = 0;

		private readonly int _endIdxOrVersion = 0;

		public JsonElement Current => default;

		object IEnumerator.Current => null;

		internal ArrayEnumerator(JsonElement target)
		{
		}

		public ArrayEnumerator GetEnumerator()
		{
			return default;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		IEnumerator<JsonElement> IEnumerable<JsonElement>.GetEnumerator()
		{
			return null;
		}

		public void Dispose()
		{
		}

		public void Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	[DebuggerDisplay("{Current,nq}")]
	public struct ObjectEnumerator : IEnumerable<JsonProperty>, IEnumerable, IEnumerator<JsonProperty>, IEnumerator, IDisposable
	{
		private readonly JsonElement _target = default;

		private int _curIdx = 0;

		private readonly int _endIdxOrVersion = 0;

		public JsonProperty Current => default;

		object IEnumerator.Current => null;

		internal ObjectEnumerator(JsonElement target)
		{
		}

		public ObjectEnumerator GetEnumerator()
		{
			return default;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		IEnumerator<JsonProperty> IEnumerable<JsonProperty>.GetEnumerator()
		{
			return null;
		}

		public void Dispose()
		{
		}

		public void Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	private readonly JsonDocument _parent = null;

	private readonly int _idx = 0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private JsonTokenType TokenType => JsonTokenType.None;

	public JsonValueKind ValueKind => JsonValueKind.Undefined;

	internal JsonElement(JsonDocument parent, int idx)
	{
	}

	public int GetArrayLength()
	{
		return 0;
	}

	public JsonElement GetProperty(string propertyName)
	{
		return default;
	}

	public bool TryGetProperty(string propertyName, out JsonElement value)
	{
		value = default;
		return false;
	}

	public bool TryGetProperty(ReadOnlySpan<char> propertyName, out JsonElement value)
	{
		value = default;
		return false;
	}

	public bool GetBoolean()
	{
		return false;
	}

	public string? GetString()
	{
		return null;
	}

	public bool TryGetInt16(out short value)
	{
		value = default;
		return false;
	}

	public short GetInt16()
	{
		return 0;
	}

	public bool TryGetInt32(out int value)
	{
		value = default;
		return false;
	}

	public int GetInt32()
	{
		return 0;
	}

	public bool TryGetInt64(out long value)
	{
		value = default;
		return false;
	}

	public long GetInt64()
	{
		return 0L;
	}

	public bool TryGetDouble(out double value)
	{
		value = default;
		return false;
	}

	public double GetDouble()
	{
		return 0.0;
	}

	public bool TryGetSingle(out float value)
	{
		value = default;
		return false;
	}

	public float GetSingle()
	{
		return 0f;
	}

	public bool TryGetDateTimeOffset(out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	public DateTimeOffset GetDateTimeOffset()
	{
		return default;
	}

	internal string GetPropertyName()
	{
		return null;
	}

	internal string GetPropertyRawText()
	{
		return null;
	}

	public void WriteTo(Utf8JsonWriter writer)
	{
	}

	public ArrayEnumerator EnumerateArray()
	{
		return default;
	}

	public ObjectEnumerator EnumerateObject()
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public JsonElement Clone()
	{
		return default;
	}

	private void CheckValidInstance()
	{
	}
}
