using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO;

[Serializable]
public abstract class TextReader : MarshalByRefObject, IDisposable
{
	[Serializable]
	private sealed class NullTextReader : TextReader
	{
		public override int Read(char[] buffer, int index, int count)
		{
			return 0;
		}

		public override string ReadLine()
		{
			return null;
		}
	}

	[Serializable]
	internal sealed class SyncTextReader : TextReader
	{
		internal readonly TextReader _in;

		internal SyncTextReader(TextReader t)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void Close()
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		protected override void Dispose(bool disposing)
		{
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override int Peek()
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override int Read()
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override int Read(char[] buffer, int index, int count)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override string ReadLine()
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override string ReadToEnd()
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override Task<string> ReadToEndAsync()
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.Synchronized)]
		public override Task<int> ReadAsync(char[] buffer, int index, int count)
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CReadToEndAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public TextReader _003C_003E4__this;

		private StringBuilder _003Csb_003E5__2;

		private char[] _003Cchars_003E5__3;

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

	public static readonly TextReader Null;

	public virtual void Close()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public virtual int Peek()
	{
		return 0;
	}

	public virtual int Read()
	{
		return 0;
	}

	public virtual int Read(char[] buffer, int index, int count)
	{
		return 0;
	}

	public virtual int Read(Span<char> buffer)
	{
		return 0;
	}

	public virtual string ReadToEnd()
	{
		return null;
	}

	public virtual string ReadLine()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CReadToEndAsync_003Ed__14))]
	public virtual Task<string> ReadToEndAsync()
	{
		return null;
	}

	public virtual Task<int> ReadAsync(char[] buffer, int index, int count)
	{
		return null;
	}

	public virtual ValueTask<int> ReadAsync(Memory<char> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	internal virtual ValueTask<int> ReadAsyncInternal(Memory<char> buffer, CancellationToken cancellationToken)
	{
		return default;
	}

	public static TextReader Synchronized(TextReader reader)
	{
		return null;
	}
}
