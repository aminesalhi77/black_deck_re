namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DefaultMember("Item")]
[IsReadOnly]
internal struct JsonElement
{
	[DebuggerDisplay("{Current,nq}")]
	internal struct ArrayEnumerator : IEnumerable<JsonElement>, IEnumerable, IEnumerator<JsonElement>, IEnumerator, IDisposable
	{
		private readonly JsonElement _target; //Field offset: 0x0
		private int _curIdx; //Field offset: 0x10
		private readonly int _endIdxOrVersion; //Field offset: 0x14

		public override JsonElement Current
		{
			 get { } //Length: 60
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 100
		}

		internal ArrayEnumerator(JsonElement target) { }

		public override void Dispose() { }

		public override JsonElement get_Current() { }

		public ArrayEnumerator GetEnumerator() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override IEnumerator<JsonElement> System.Collections.Generic.IEnumerable<System.Text.Json.JsonElement>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[DebuggerDisplay("{Current,nq}")]
	internal struct ObjectEnumerator : IEnumerable<JsonProperty>, IEnumerable, IEnumerator<JsonProperty>, IEnumerator, IDisposable
	{
		private readonly JsonElement _target; //Field offset: 0x0
		private int _curIdx; //Field offset: 0x10
		private readonly int _endIdxOrVersion; //Field offset: 0x14

		public override JsonProperty Current
		{
			 get { } //Length: 116
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 120
		}

		internal ObjectEnumerator(JsonElement target) { }

		public override void Dispose() { }

		public override JsonProperty get_Current() { }

		public ObjectEnumerator GetEnumerator() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override IEnumerator<JsonProperty> System.Collections.Generic.IEnumerable<System.Text.Json.JsonProperty>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	private readonly JsonDocument _parent; //Field offset: 0x0
	private readonly int _idx; //Field offset: 0x8

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private JsonTokenType TokenType
	{
		private get { } //Length: 64
	}

	public JsonValueKind ValueKind
	{
		 get { } //Length: 156
	}

	internal JsonElement(JsonDocument parent, int idx) { }

	private void CheckValidInstance() { }

	public JsonElement Clone() { }

	public ArrayEnumerator EnumerateArray() { }

	public ObjectEnumerator EnumerateObject() { }

	private JsonTokenType get_TokenType() { }

	public JsonValueKind get_ValueKind() { }

	public int GetArrayLength() { }

	public bool GetBoolean() { }

	public DateTimeOffset GetDateTimeOffset() { }

	public double GetDouble() { }

	public short GetInt16() { }

	public int GetInt32() { }

	public long GetInt64() { }

	[NullableContext(1)]
	public JsonElement GetProperty(string propertyName) { }

	internal string GetPropertyName() { }

	internal string GetPropertyRawText() { }

	public float GetSingle() { }

	[NullableContext(2)]
	public string GetString() { }

	[NullableContext(1)]
	public virtual string ToString() { }

	public bool TryGetDateTimeOffset(out DateTimeOffset value) { }

	public bool TryGetDouble(out double value) { }

	public bool TryGetInt16(out short value) { }

	public bool TryGetInt32(out int value) { }

	public bool TryGetInt64(out long value) { }

	public bool TryGetProperty(ReadOnlySpan<Char> propertyName, out JsonElement value) { }

	[NullableContext(1)]
	public bool TryGetProperty(string propertyName, out JsonElement value) { }

	public bool TryGetSingle(out float value) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer) { }

}

