using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text.Json;

internal sealed class JsonDocument : IDisposable
{
	internal readonly struct DbRow
	{
		private readonly int _location = 0;

		private readonly int _sizeOrLengthUnion = 0;

		private readonly int _numberOfRowsAndTypeUnion = 0;

		internal int Location => 0;

		internal int SizeOrLength => 0;

		internal bool IsUnknownSize => false;

		internal bool HasComplexChildren => false;

		internal int NumberOfRows => 0;

		internal JsonTokenType TokenType => JsonTokenType.None;

		internal bool IsSimpleValue => false;

		internal DbRow(JsonTokenType jsonTokenType, int location, int sizeOrLength)
		{
		}
	}

	private struct MetadataDb : IDisposable
	{
		private byte[] _data = null;

		private bool _convertToAlloc = false;

		private bool _isLocked = false;

		internal int Length { get; private set; } = 0;

		private MetadataDb(byte[] initialDb, bool isLocked, bool convertToAlloc)
		{
		}

		internal MetadataDb(byte[] completeDb)
		{
		}

		internal static MetadataDb CreateRented(int payloadLength, bool convertToAlloc)
		{
			return default;
		}

		public void Dispose()
		{
		}

		internal void CompleteAllocations()
		{
		}

		internal void Append(JsonTokenType tokenType, int startLocation, int length)
		{
		}

		private void Enlarge()
		{
		}

		internal void SetLength(int index, int length)
		{
		}

		internal void SetNumberOfRows(int index, int numberOfRows)
		{
		}

		internal void SetHasComplexChildren(int index)
		{
		}

		internal int FindIndexOfFirstUnsetSizeOrLength(JsonTokenType lookupType)
		{
			return 0;
		}

		private int FindOpenElement(JsonTokenType lookupType)
		{
			return 0;
		}

		internal DbRow Get(int index)
		{
			return default;
		}

		internal JsonTokenType GetJsonTokenType(int index)
		{
			return JsonTokenType.None;
		}

		internal MetadataDb CopySegment(int startIndex, int endIndex)
		{
			return default;
		}
	}

	private struct StackRow
	{
		internal int SizeOrLength = 0;

		internal int NumberOfRows = 0;

		internal StackRow(int sizeOrLength = 0, int numberOfRows = -1)
		{
		}
	}

	private struct StackRowStack(int initialSize) : IDisposable
	{
		private byte[] _rentedBuffer = null;

		private int _topOfStack = 0;

		public void Dispose()
		{
		}

		internal void Push(StackRow row)
		{
		}

		internal StackRow Pop()
		{
			return default;
		}

		private void Enlarge()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CParseAsyncCore_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<JsonDocument> _003C_003Et__builder;

		public Stream utf8Json;

		public CancellationToken cancellationToken;

		public JsonDocumentOptions options;

		private ConfiguredTaskAwaitable<ArraySegment<byte>>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CReadToEndAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ArraySegment<byte>> _003C_003Et__builder;

		public Stream stream;

		public CancellationToken cancellationToken;

		private int _003Cwritten_003E5__2;

		private byte[] _003Crented_003E5__3;

		private int _003Cutf8BomLength_003E5__4;

		private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private ReadOnlyMemory<byte> _utf8Json;

	private MetadataDb _parsedData;

	private byte[] _extraRentedArrayPoolBytes;

	private bool _hasExtraRentedArrayPoolBytes;

	private PooledByteBufferWriter _extraPooledByteBufferWriter;

	private bool _hasExtraPooledByteBufferWriter;

	internal bool IsDisposable { get; }

	public JsonElement RootElement => default;

	private JsonDocument(ReadOnlyMemory<byte> utf8Json, MetadataDb parsedData, byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null, bool isDisposable = true)
	{
	}

	public void Dispose()
	{
	}

	public void WriteTo(Utf8JsonWriter writer)
	{
	}

	internal JsonTokenType GetJsonTokenType(int index)
	{
		return JsonTokenType.None;
	}

	internal int GetArrayLength(int index)
	{
		return 0;
	}

	internal int GetEndIndex(int index, bool includeEndElement)
	{
		return 0;
	}

	internal ReadOnlyMemory<byte> GetRawValue(int index, bool includeQuotes)
	{
		return default;
	}

	private ReadOnlyMemory<byte> GetPropertyRawValue(int valueIndex)
	{
		return default;
	}

	internal string GetString(int index, JsonTokenType expectedType)
	{
		return null;
	}

	internal string GetNameOfPropertyValue(int index)
	{
		return null;
	}

	internal bool TryGetValue(int index, out short value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out int value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out long value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out double value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out float value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	internal string GetRawValueAsString(int index)
	{
		return null;
	}

	internal string GetPropertyRawValueAsString(int valueIndex)
	{
		return null;
	}

	internal JsonElement CloneElement(int index)
	{
		return default;
	}

	internal void WriteElementTo(int index, Utf8JsonWriter writer)
	{
	}

	private void WriteComplexElement(int index, Utf8JsonWriter writer)
	{
	}

	private ReadOnlySpan<byte> UnescapeString(in DbRow row, out ArraySegment<byte> rented)
	{
		rented = default;
		return default;
	}

	private static void ClearAndReturn(ArraySegment<byte> rented)
	{
	}

	private void WritePropertyName(in DbRow row, Utf8JsonWriter writer)
	{
	}

	private void WriteString(in DbRow row, Utf8JsonWriter writer)
	{
	}

	private static void Parse(ReadOnlySpan<byte> utf8JsonSpan, JsonReaderOptions readerOptions, ref MetadataDb database, ref StackRowStack stack)
	{
	}

	private void CheckNotDisposed()
	{
	}

	private void CheckExpectedType(JsonTokenType expected, JsonTokenType actual)
	{
	}

	public static JsonDocument Parse(ReadOnlyMemory<byte> utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions))
	{
		return null;
	}

	public static JsonDocument Parse(Stream utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions))
	{
		return null;
	}

	public static Task<JsonDocument> ParseAsync(Stream utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions), CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CParseAsyncCore_003Ed__67))]
	private static Task<JsonDocument> ParseAsyncCore(Stream utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions), CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	private static JsonDocument Parse(ReadOnlyMemory<byte> utf8Json, JsonReaderOptions readerOptions, byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null)
	{
		return null;
	}

	private static ArraySegment<byte> ReadToEnd(Stream stream)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CReadToEndAsync_003Ed__78))]
	private static Task<ArraySegment<byte>> ReadToEndAsync(Stream stream, CancellationToken cancellationToken)
	{
		return null;
	}

	internal bool TryGetNamedPropertyValue(int index, ReadOnlySpan<char> propertyName, out JsonElement value)
	{
		value = default;
		return false;
	}

	private bool TryGetNamedPropertyValue(int startIndex, int endIndex, ReadOnlySpan<byte> propertyName, out JsonElement value)
	{
		value = default;
		return false;
	}
}
