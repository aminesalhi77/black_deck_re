using System.Diagnostics;
using System.IO;
using System.IO.Pipelines;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Cysharp.Net.Http;

internal class YetAnotherHttpHttpContent : HttpContent
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSerializeToStreamAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public YetAnotherHttpHttpContent _003C_003E4__this;

		public Stream stream;

		public CancellationToken cancellationToken;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__2;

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

	private readonly RequestContext _requestContext;

	private readonly PipeReader _pipeReader;

	internal YetAnotherHttpHttpContent(RequestContext requestContext, PipeReader pipeReader)
	{
	}

	protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CSerializeToStreamAsync_003Ed__4))]
	protected Task SerializeToStreamAsync(Stream stream, TransportContext? context, CancellationToken cancellationToken)
	{
		return null;
	}

	protected override Task<Stream> CreateContentReadStreamAsync()
	{
		return null;
	}

	protected Task<Stream> CreateContentReadStreamAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	protected override bool TryComputeLength(out long length)
	{
		length = default;
		return false;
	}

	protected override void Dispose(bool disposing)
	{
	}
}
