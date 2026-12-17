using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Grpc.Net.Client.Internal.Http;

internal sealed class WinHttpUnaryContent<TRequest, TResponse> : HttpContent where TRequest : class where TResponse : class
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWriteMessageCore_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Task writeMessageTask;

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

	private readonly TRequest _request;

	private readonly Func<TRequest, Stream, Task> _startCallback;

	private readonly GrpcCall<TRequest, TResponse> _call;

	public WinHttpUnaryContent(TRequest request, Func<TRequest, Stream, Task> startCallback, GrpcCall<TRequest, TResponse> call)
	{
	}

	protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
	{
		return null;
	}

	[AsyncStateMachine(typeof(WinHttpUnaryContent<, >._003CWriteMessageCore_003Ed__5))]
	private static Task WriteMessageCore(Task writeMessageTask)
	{
		return null;
	}

	protected override bool TryComputeLength(out long length)
	{
		length = default;
		return false;
	}

	private int GetPayloadLength()
	{
		return 0;
	}
}
