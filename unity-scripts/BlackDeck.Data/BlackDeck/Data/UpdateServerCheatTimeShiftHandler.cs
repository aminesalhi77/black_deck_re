using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Data;

internal class UpdateServerCheatTimeShiftHandler : DataHandlerAsyncBase<UpdateServerCheatTimeShiftRequest, UpdateServerCheatTimeShiftResult>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CHandleRequest_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IDataRequestContext context;

		public UpdateServerCheatTimeShiftRequest request;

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

	[AsyncStateMachine(typeof(_003CHandleRequest_003Ed__0))]
	protected override UniTask<bool> HandleRequest(UpdateServerCheatTimeShiftRequest request, IDataRequestContext context, CancellationToken token)
	{
		return default;
	}
}
