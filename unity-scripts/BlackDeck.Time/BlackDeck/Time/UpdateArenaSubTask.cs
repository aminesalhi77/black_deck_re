using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Time;

public class UpdateArenaSubTask : IUpdateEverySecondSubTask
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UpdateEverySecondContext context;

		private DateTime _003CtimeRanking_003E5__2;

		private UniTask<DataRequestArenaSeasonStart>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestArenaSeasonComplete>.Awaiter _003C_003Eu__2;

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

	public bool Check(UpdateEverySecondContext context)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CExecute_003Ed__1))]
	public UniTask Execute(UpdateEverySecondContext context)
	{
		return default;
	}
}
