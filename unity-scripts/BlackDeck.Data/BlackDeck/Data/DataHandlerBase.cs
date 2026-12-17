using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Data;

internal abstract class DataHandlerBase<TRequest, TResult> : IDataRequestHandler where TRequest : notnull, IDataRequest<TRequest, TResult> where TResult : notnull, IDataRequestResult, new()
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CHandleRequest_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IDataRequest request;

		public DataHandlerBase<TRequest, TResult> _003C_003E4__this;

		public IDataRequestContext context;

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

	[AsyncStateMachine(typeof(DataHandlerBase<, >._003CHandleRequest_003Ed__0))]
	public UniTask<bool> HandleRequest(IDataRequest request, IDataRequestContext context, CancellationToken token)
	{
		return default;
	}

	private void PreProcess(TRequest request, IDataRequestContext context)
	{
	}

	protected abstract bool HandleRequest(TRequest request, IDataRequestContext context);
}
