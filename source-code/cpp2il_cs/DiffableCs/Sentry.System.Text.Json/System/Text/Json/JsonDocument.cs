namespace System.Text.Json;

internal sealed class JsonDocument : IDisposable
{
	[CompilerGenerated]
	private struct <ParseAsyncCore>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JsonDocument> <>t__builder; //Field offset: 0x8
		public Stream utf8Json; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public JsonDocumentOptions options; //Field offset: 0x30
		private ConfiguredTaskAwaiter<ArraySegment<Byte>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadToEndAsync>d__78 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ArraySegment`1<Byte>> <>t__builder; //Field offset: 0x8
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private int <written>5__2; //Field offset: 0x30
		private Byte[] <rented>5__3; //Field offset: 0x38
		private int <utf8BomLength>5__4; //Field offset: 0x40
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[IsReadOnly]
	public struct DbRow
	{
		private readonly int _location; //Field offset: 0x0
		private readonly int _sizeOrLengthUnion; //Field offset: 0x4
		private readonly int _numberOfRowsAndTypeUnion; //Field offset: 0x8

		internal bool HasComplexChildren
		{
			internal get { } //Length: 12
		}

		internal bool IsSimpleValue
		{
			internal get { } //Length: 20
		}

		internal bool IsUnknownSize
		{
			internal get { } //Length: 16
		}

		internal int Location
		{
			internal get { } //Length: 8
		}

		internal int NumberOfRows
		{
			internal get { } //Length: 12
		}

		internal int SizeOrLength
		{
			internal get { } //Length: 12
		}

		internal JsonTokenType TokenType
		{
			internal get { } //Length: 12
		}

		internal DbRow(JsonTokenType jsonTokenType, int location, int sizeOrLength) { }

		internal bool get_HasComplexChildren() { }

		internal bool get_IsSimpleValue() { }

		internal bool get_IsUnknownSize() { }

		internal int get_Location() { }

		internal int get_NumberOfRows() { }

		internal int get_SizeOrLength() { }

		internal JsonTokenType get_TokenType() { }

	}

	private struct MetadataDb : IDisposable
	{
		[CompilerGenerated]
		private int <Length>k__BackingField; //Field offset: 0x0
		private Byte[] _data; //Field offset: 0x8
		private bool _convertToAlloc; //Field offset: 0x10
		private bool _isLocked; //Field offset: 0x11

		internal int Length
		{
			[CompilerGenerated]
			[IsReadOnly]
			internal get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		private MetadataDb(Byte[] initialDb, bool isLocked, bool convertToAlloc) { }

		internal MetadataDb(Byte[] completeDb) { }

		internal void Append(JsonTokenType tokenType, int startLocation, int length) { }

		internal void CompleteAllocations() { }

		internal MetadataDb CopySegment(int startIndex, int endIndex) { }

		internal static MetadataDb CreateRented(int payloadLength, bool convertToAlloc) { }

		public override void Dispose() { }

		private void Enlarge() { }

		internal int FindIndexOfFirstUnsetSizeOrLength(JsonTokenType lookupType) { }

		private int FindOpenElement(JsonTokenType lookupType) { }

		internal DbRow Get(int index) { }

		[CompilerGenerated]
		[IsReadOnly]
		internal int get_Length() { }

		internal JsonTokenType GetJsonTokenType(int index) { }

		[CompilerGenerated]
		private void set_Length(int value) { }

		internal void SetHasComplexChildren(int index) { }

		internal void SetLength(int index, int length) { }

		internal void SetNumberOfRows(int index, int numberOfRows) { }

	}

	private struct StackRow
	{
		internal int SizeOrLength; //Field offset: 0x0
		internal int NumberOfRows; //Field offset: 0x4

		internal StackRow(int sizeOrLength = 0, int numberOfRows = -1) { }

	}

	private struct StackRowStack : IDisposable
	{
		private Byte[] _rentedBuffer; //Field offset: 0x0
		private int _topOfStack; //Field offset: 0x8

		public StackRowStack(int initialSize) { }

		public override void Dispose() { }

		private void Enlarge() { }

		internal StackRow Pop() { }

		internal void Push(StackRow row) { }

	}

	private ReadOnlyMemory<Byte> _utf8Json; //Field offset: 0x10
	private MetadataDb _parsedData; //Field offset: 0x20
	private Byte[] _extraRentedArrayPoolBytes; //Field offset: 0x38
	private bool _hasExtraRentedArrayPoolBytes; //Field offset: 0x40
	private PooledByteBufferWriter _extraPooledByteBufferWriter; //Field offset: 0x48
	private bool _hasExtraPooledByteBufferWriter; //Field offset: 0x50
	[CompilerGenerated]
	private readonly bool <IsDisposable>k__BackingField; //Field offset: 0x51

	internal bool IsDisposable
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public JsonElement RootElement
	{
		 get { } //Length: 44
	}

	private JsonDocument(ReadOnlyMemory<Byte> utf8Json, MetadataDb parsedData, Byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null, bool isDisposable = true) { }

	private void CheckExpectedType(JsonTokenType expected, JsonTokenType actual) { }

	private void CheckNotDisposed() { }

	private static void ClearAndReturn(ArraySegment<Byte> rented) { }

	internal JsonElement CloneElement(int index) { }

	public override void Dispose() { }

	[CompilerGenerated]
	internal bool get_IsDisposable() { }

	public JsonElement get_RootElement() { }

	internal int GetArrayLength(int index) { }

	internal int GetEndIndex(int index, bool includeEndElement) { }

	internal JsonTokenType GetJsonTokenType(int index) { }

	internal string GetNameOfPropertyValue(int index) { }

	private ReadOnlyMemory<Byte> GetPropertyRawValue(int valueIndex) { }

	internal string GetPropertyRawValueAsString(int valueIndex) { }

	internal ReadOnlyMemory<Byte> GetRawValue(int index, bool includeQuotes) { }

	internal string GetRawValueAsString(int index) { }

	internal string GetString(int index, JsonTokenType expectedType) { }

	private static JsonDocument Parse(ReadOnlyMemory<Byte> utf8Json, JsonReaderOptions readerOptions, Byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null) { }

	[NullableContext(1)]
	public static JsonDocument Parse(Stream utf8Json, JsonDocumentOptions options = null) { }

	public static JsonDocument Parse(ReadOnlyMemory<Byte> utf8Json, JsonDocumentOptions options = null) { }

	private static void Parse(ReadOnlySpan<Byte> utf8JsonSpan, JsonReaderOptions readerOptions, ref MetadataDb database, ref StackRowStack stack) { }

	[NullableContext(1)]
	public static Task<JsonDocument> ParseAsync(Stream utf8Json, JsonDocumentOptions options = null, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<ParseAsyncCore>d__67))]
	private static Task<JsonDocument> ParseAsyncCore(Stream utf8Json, JsonDocumentOptions options = null, CancellationToken cancellationToken = null) { }

	private static ArraySegment<Byte> ReadToEnd(Stream stream) { }

	[AsyncStateMachine(typeof(<ReadToEndAsync>d__78))]
	private static Task<ArraySegment`1<Byte>> ReadToEndAsync(Stream stream, CancellationToken cancellationToken) { }

	private bool TryGetNamedPropertyValue(int startIndex, int endIndex, ReadOnlySpan<Byte> propertyName, out JsonElement value) { }

	internal bool TryGetNamedPropertyValue(int index, ReadOnlySpan<Char> propertyName, out JsonElement value) { }

	internal bool TryGetValue(int index, out long value) { }

	internal bool TryGetValue(int index, out short value) { }

	internal bool TryGetValue(int index, out DateTimeOffset value) { }

	internal bool TryGetValue(int index, out float value) { }

	internal bool TryGetValue(int index, out double value) { }

	internal bool TryGetValue(int index, out int value) { }

	private ReadOnlySpan<Byte> UnescapeString(in DbRow row, out ArraySegment<Byte>& rented) { }

	private void WriteComplexElement(int index, Utf8JsonWriter writer) { }

	internal void WriteElementTo(int index, Utf8JsonWriter writer) { }

	private void WritePropertyName(in DbRow row, Utf8JsonWriter writer) { }

	private void WriteString(in DbRow row, Utf8JsonWriter writer) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer) { }

}

