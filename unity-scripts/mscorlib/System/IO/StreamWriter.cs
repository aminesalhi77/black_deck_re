using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO;

[Serializable]
public class StreamWriter : TextWriter
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CDisposeAsyncCore_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder _003C_003Et__builder;

		public StreamWriter _003C_003E4__this;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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
	private struct _003CWriteAsyncInternal_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public int charPos;

		public int charLen;

		public StreamWriter _this;

		public char[] charBuffer;

		public CancellationToken cancellationToken;

		public ReadOnlyMemory<char> source;

		public bool appendNewLine;

		public char[] coreNewLine;

		public bool autoFlush;

		private int _003Ccopied_003E5__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private int _003Ci_003E5__3;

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
	private struct _003CFlushAsyncInternal_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public bool haveWrittenPreamble;

		public StreamWriter _this;

		public Encoding encoding;

		public Stream stream;

		public CancellationToken cancellationToken;

		public Encoder encoder;

		public char[] charBuffer;

		public int charPos;

		public byte[] byteBuffer;

		public bool flushEncoder;

		public bool flushStream;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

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

	internal const int DefaultBufferSize = 1024;

	private const int DefaultFileStreamBufferSize = 4096;

	private const int MinBufferSize = 128;

	private const int DontCopyOnWriteLineThreshold = 512;

	public new static readonly StreamWriter Null;

	private Stream _stream;

	private Encoding _encoding;

	private Encoder _encoder;

	private byte[] _byteBuffer;

	private char[] _charBuffer;

	private int _charPos;

	private int _charLen;

	private bool _autoFlush;

	private bool _haveWrittenPreamble;

	private bool _closable;

	private Task _asyncWriteTask;

	private static Encoding UTF8NoBOM => null;

	public virtual bool AutoFlush
	{
		set
		{
		}
	}

	public virtual Stream BaseStream => null;

	internal bool LeaveOpen => false;

	public override Encoding Encoding => null;

	private int CharPos_Prop
	{
		set
		{
		}
	}

	private bool HaveWrittenPreamble_Prop
	{
		set
		{
		}
	}

	private void CheckAsyncTaskInProgress()
	{
	}

	private static void ThrowAsyncIOInProgress()
	{
	}

	internal StreamWriter()
	{
	}

	public StreamWriter(Stream stream)
	{
	}

	public StreamWriter(Stream stream, Encoding encoding)
	{
	}

	public StreamWriter(Stream stream, Encoding encoding, int bufferSize)
	{
	}

	public StreamWriter(Stream stream, Encoding encoding, int bufferSize, bool leaveOpen)
	{
	}

	public StreamWriter(string path)
	{
	}

	public StreamWriter(string path, bool append, Encoding encoding, int bufferSize)
	{
	}

	private void Init(Stream streamArg, Encoding encodingArg, int bufferSize, bool shouldLeaveOpen)
	{
	}

	public override void Close()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override ValueTask DisposeAsync()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDisposeAsyncCore_003Ed__33))]
	private ValueTask DisposeAsyncCore()
	{
		return default;
	}

	private void CloseStreamFromDispose(bool disposing)
	{
	}

	public override void Flush()
	{
	}

	private void Flush(bool flushStream, bool flushEncoder)
	{
	}

	public override void Write(char value)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(char[] buffer)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(char[] buffer, int index, int count)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(ReadOnlySpan<char> buffer)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void WriteSpan(ReadOnlySpan<char> buffer, bool appendNewLine)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Write(string value)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void WriteLine(string value)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void WriteLine(ReadOnlySpan<char> value)
	{
	}

	public override Task WriteAsync(char[] buffer, int index, int count)
	{
		return null;
	}

	public override Task WriteAsync(ReadOnlyMemory<char> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CWriteAsyncInternal_003Ed__62))]
	private static Task WriteAsyncInternal(StreamWriter _this, ReadOnlyMemory<char> source, char[] charBuffer, int charPos, int charLen, char[] coreNewLine, bool autoFlush, bool appendNewLine, CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task WriteLineAsync(char[] buffer, int index, int count)
	{
		return null;
	}

	public override Task WriteLineAsync(ReadOnlyMemory<char> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public override Task FlushAsync()
	{
		return null;
	}

	private Task FlushAsyncInternal(bool flushStream, bool flushEncoder, char[] sCharBuffer, int sCharPos, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CFlushAsyncInternal_003Ed__74))]
	private static Task FlushAsyncInternal(StreamWriter _this, bool flushStream, bool flushEncoder, char[] charBuffer, int charPos, bool haveWrittenPreamble, Encoding encoding, Encoder encoder, byte[] byteBuffer, Stream stream, CancellationToken cancellationToken)
	{
		return null;
	}
}
