using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureLoadingTaskDataRequest : FeatureLoadingTask
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLoadingTaskDataRequest _003C_003E4__this;

		public CancellationToken cancellationToken;

		public FeatureLoading loading;

		private bool _003CuseCompression_003E5__2;

		private IReadOnlyDictionary<string, string> _003Clocal_003E5__3;

		private Dictionary<string, bool> _003Csend_003E5__4;

		private IGameRandom _003Crandom_003E5__5;

		private IGameTime _003Ctime_003E5__6;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultProfileGet>>.Awaiter _003C_003Eu__2;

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

	private bool IsCopyToStage => false;

	public FeatureLoadingTaskDataRequest()
		: base(null)
	{
	}

	protected override bool CanExecute(FeatureLoading loading)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CExecute_003Ed__4))]
	protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
	{
		return default;
	}
}
