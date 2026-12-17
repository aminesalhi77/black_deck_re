using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO.Pipelines;

public abstract class PipeReader
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCopyToAsyncCore_003Ed__16<TStream> : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public PipeReader _003C_003E4__this;

		public CancellationToken cancellationToken;

		public Func<TStream, ReadOnlyMemory<byte>, CancellationToken, ValueTask<FlushResult>> writeAsync;

		public TStream destination;

		private ReadResult _003Cresult_003E5__2;

		private ReadOnlySequence<byte> _003Cbuffer_003E5__3;

		private SequencePosition _003Cposition_003E5__4;

		private SequencePosition _003Cconsumed_003E5__5;

		private ConfiguredValueTaskAwaitable<ReadResult>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private ConfiguredValueTaskAwaitable<FlushResult>.ConfiguredValueTaskAwaiter _003C_003Eu__2;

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

	private PipeReaderStream _stream;

	public abstract ValueTask<ReadResult> ReadAsync(CancellationToken cancellationToken = default(CancellationToken));

	public abstract void AdvanceTo(SequencePosition consumed);

	public virtual Stream AsStream(bool leaveOpen = false)
	{
		return null;
	}

	public abstract void Complete(Exception? exception = null);

	public virtual ValueTask CompleteAsync(Exception? exception = null)
	{
		return default;
	}

	public virtual Task CopyToAsync(Stream destination, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CCopyToAsyncCore_003Ed__16<>))]
	private Task CopyToAsyncCore<TStream>(TStream destination, Func<TStream, ReadOnlyMemory<byte>, CancellationToken, ValueTask<FlushResult>> writeAsync, CancellationToken cancellationToken)
	{
		return null;
	}
}
