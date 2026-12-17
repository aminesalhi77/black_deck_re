using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO;

[Serializable]
public class StreamReader : TextReader
{
	private class NullStreamReader : StreamReader
	{
		public override Stream BaseStream => null;

		public override Encoding CurrentEncoding => null;

		internal NullStreamReader()
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		public override int Peek()
		{
			return 0;
		}

		public override int Read()
		{
			return 0;
		}

		public override int Read(char[] buffer, int index, int count)
		{
			return 0;
		}

		public override string ReadLine()
		{
			return null;
		}

		public override string ReadToEnd()
		{
			return null;
		}

		internal override int ReadBuffer()
		{
			return 0;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CReadToEndAsyncInternal_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public StreamReader _003C_003E4__this;

		private StringBuilder _003Csb_003E5__2;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CReadAsyncInternal_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder<int> _003C_003Et__builder;

		public StreamReader _003C_003E4__this;

		public Memory<char> buffer;

		public CancellationToken cancellationToken;

		private int _003CcharsRead_003E5__2;

		private bool _003CreadToUserBuffer_003E5__3;

		private byte[] _003CtmpByteBuffer_003E5__4;

		private Stream _003CtmpStream_003E5__5;

		private int _003Ccount_003E5__6;

		private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private int _003Cn_003E5__7;

		private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__2;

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
	private struct _003CReadBufferAsync_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

		public StreamReader _003C_003E4__this;

		private byte[] _003CtmpByteBuffer_003E5__2;

		private Stream _003CtmpStream_003E5__3;

		private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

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

	public new static readonly StreamReader Null;

	private Stream _stream;

	private Encoding _encoding;

	private Decoder _decoder;

	private byte[] _byteBuffer;

	private char[] _charBuffer;

	private int _charPos;

	private int _charLen;

	private int _byteLen;

	private int _bytePos;

	private int _maxCharsPerBuffer;

	private bool _detectEncoding;

	private bool _checkPreamble;

	private bool _isBlocked;

	private bool _closable;

	private Task _asyncReadTask;

	public virtual Encoding CurrentEncoding => null;

	public virtual Stream BaseStream => null;

	internal bool LeaveOpen => false;

	private void CheckAsyncTaskInProgress()
	{
	}

	private static void ThrowAsyncIOInProgress()
	{
	}

	internal StreamReader()
	{
	}

	public StreamReader(Stream stream)
	{
	}

	public StreamReader(Stream stream, bool detectEncodingFromByteOrderMarks)
	{
	}

	public StreamReader(Stream stream, Encoding encoding)
	{
	}

	public StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks)
	{
	}

	public StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen)
	{
	}

	public StreamReader(string path)
	{
	}

	public StreamReader(string path, bool detectEncodingFromByteOrderMarks)
	{
	}

	public StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks)
	{
	}

	public StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize)
	{
	}

	private void Init(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen)
	{
	}

	internal void Init(Stream stream)
	{
	}

	public override void Close()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override int Peek()
	{
		return 0;
	}

	public override int Read()
	{
		return 0;
	}

	public override int Read(char[] buffer, int index, int count)
	{
		return 0;
	}

	public override int Read(Span<char> buffer)
	{
		return 0;
	}

	private int ReadSpan(Span<char> buffer)
	{
		return 0;
	}

	public override string ReadToEnd()
	{
		return null;
	}

	private void CompressBuffer(int n)
	{
	}

	private void DetectEncoding()
	{
	}

	private bool IsPreamble()
	{
		return false;
	}

	internal virtual int ReadBuffer()
	{
		return 0;
	}

	private int ReadBuffer(Span<char> userBuffer, out bool readToUserBuffer)
	{
		readToUserBuffer = default;
		return 0;
	}

	public override string ReadLine()
	{
		return null;
	}

	public override Task<string> ReadToEndAsync()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CReadToEndAsyncInternal_003Ed__63))]
	private Task<string> ReadToEndAsyncInternal()
	{
		return null;
	}

	public override Task<int> ReadAsync(char[] buffer, int index, int count)
	{
		return null;
	}

	public override ValueTask<int> ReadAsync(Memory<char> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CReadAsyncInternal_003Ed__66))]
	internal override ValueTask<int> ReadAsyncInternal(Memory<char> buffer, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CReadBufferAsync_003Ed__69))]
	private Task<int> ReadBufferAsync()
	{
		return null;
	}

	internal bool DataAvailable()
	{
		return false;
	}
}
