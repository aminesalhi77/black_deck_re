using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public sealed class FeatureLoadingTaskInventoryCheck : FeatureLoadingTask
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		private IFeatureIAP _003CfeatureIAP_003E5__2;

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

	public FeatureLoadingTaskInventoryCheck()
		: base(null)
	{
	}

	protected override bool CanExecute(FeatureLoading loading)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CExecute_003Ed__2))]
	protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
	{
		return default;
	}
}
