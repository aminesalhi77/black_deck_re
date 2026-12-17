using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.UI;

public class AutoCloseInfoPopUp : InfoPopUp
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCloseTimer_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public AutoCloseInfoPopUp _003C_003E4__this;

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

	private bool _isHide;

	protected override void AfterOpen()
	{
	}

	[AsyncStateMachine(typeof(_003CCloseTimer_003Ed__2))]
	private UniTaskVoid CloseTimer(CancellationToken token)
	{
		return default;
	}

	public override void Hide(bool animated = true)
	{
	}
}
