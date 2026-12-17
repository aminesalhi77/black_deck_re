using System;
using System.IO;

namespace Google.Protobuf;

public sealed class CodedOutputStream : IDisposable
{
	public sealed class OutOfSpaceException : IOException
	{
		internal OutOfSpaceException()
		{
		}
	}

	public static readonly int DefaultBufferSize;

	private readonly bool leaveOpen;

	private readonly byte[] buffer;

	private WriterInternalState state;

	private readonly Stream output;

	public bool Deterministic { get; }

	internal byte[] InternalBuffer => null;

	internal Stream InternalOutputStream => null;

	internal ref WriterInternalState InternalState
	{
		get
		{
			throw null;
		}
	}

	public static int ComputeUInt64Size(ulong value)
	{
		return 0;
	}

	public static int ComputeInt64Size(long value)
	{
		return 0;
	}

	public static int ComputeInt32Size(int value)
	{
		return 0;
	}

	public static int ComputeFixed64Size(ulong value)
	{
		return 0;
	}

	public static int ComputeFixed32Size(uint value)
	{
		return 0;
	}

	public static int ComputeStringSize(string value)
	{
		return 0;
	}

	public static int ComputeMessageSize(IMessage value)
	{
		return 0;
	}

	public static int ComputeBytesSize(ByteString value)
	{
		return 0;
	}

	public static int ComputeUInt32Size(uint value)
	{
		return 0;
	}

	public static int ComputeEnumSize(int value)
	{
		return 0;
	}

	public static int ComputeLengthSize(int length)
	{
		return 0;
	}

	public static int ComputeRawVarint32Size(uint value)
	{
		return 0;
	}

	public static int ComputeRawVarint64Size(ulong value)
	{
		return 0;
	}

	public static int ComputeTagSize(int fieldNumber)
	{
		return 0;
	}

	public CodedOutputStream(byte[] flatArray)
	{
	}

	private CodedOutputStream(byte[] buffer, int offset, int length)
	{
	}

	private CodedOutputStream(Stream output, byte[] buffer, bool leaveOpen)
	{
	}

	public CodedOutputStream(Stream output)
	{
	}

	public CodedOutputStream(Stream output, int bufferSize, bool leaveOpen)
	{
	}

	public void WriteRawMessage(IMessage value)
	{
	}

	public void Dispose()
	{
	}

	public void Flush()
	{
	}

	public void CheckNoSpaceLeft()
	{
	}
}
