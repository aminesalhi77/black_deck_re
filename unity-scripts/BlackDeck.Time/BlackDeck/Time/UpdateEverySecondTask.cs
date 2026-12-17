using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Time;

internal class UpdateEverySecondTask : ITimeModuleTask, ITimeModuleSubTask
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DateTime timeUtc;

		public CancellationToken cancellationToken;

		public UpdateEverySecondTask _003C_003E4__this;

		private UpdateEverySecondContext _003Ccontext_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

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

	private readonly List<IUpdateEverySecondSubTask> _subTasks;

	private readonly List<UniTask> _tasks;

	public DateTime Time { get; private set; }

	public UpdateEverySecondTask(DateTime startTime = default(DateTime))
	{
	}

	[AsyncStateMachine(typeof(_003CExecute_003Ed__7))]
	public UniTask Execute(DateTime timeUtc, CancellationToken cancellationToken)
	{
		return default;
	}
}
