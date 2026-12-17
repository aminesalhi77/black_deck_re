using System;
using System.IO;

namespace Google.Protobuf;

public sealed class CodedInputStream : IDisposable
{
	private readonly bool leaveOpen;

	private readonly byte[] buffer;

	private readonly Stream input;

	private ParserInternalState state;

	internal bool DiscardUnknownFields
	{
		set
		{
		}
	}

	internal ExtensionRegistry ExtensionRegistry
	{
		set
		{
		}
	}

	internal byte[] InternalBuffer => null;

	internal Stream InternalInputStream => null;

	internal ref ParserInternalState InternalState
	{
		get
		{
			throw null;
		}
	}

	public CodedInputStream(byte[] buffer)
	{
	}

	public CodedInputStream(byte[] buffer, int offset, int length)
	{
	}

	public CodedInputStream(Stream input)
	{
	}

	public CodedInputStream(Stream input, bool leaveOpen)
	{
	}

	internal CodedInputStream(Stream input, byte[] buffer, int bufferPos, int bufferSize, bool leaveOpen)
	{
	}

	public void Dispose()
	{
	}

	internal void CheckReadEndOfStreamTag()
	{
	}

	public void ReadRawMessage(IMessage message)
	{
	}
}
