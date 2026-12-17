using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public sealed class FeatureLoadingTaskConfigsInfo : FeatureLoadingTask
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLoading loading;

		public CancellationToken cancellationToken;

		public FeatureLoadingTaskConfigsInfo _003C_003E4__this;

		private NetworkRequestBase2<NetworkResultConfigsGetStartup> _003CsyncRequest_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultConfigsGetStartup>>.Awaiter _003C_003Eu__1;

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

	public FeatureLoadingTaskConfigsInfo()
		: base(null)
	{
	}

	protected override bool CanExecute(FeatureLoading loading)
	{
		return false;
	}

	private static bool HasCurrentVersion(Version version, IReadOnlyList<VersionConfig>? versions)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CExecute_003Ed__3))]
	protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
	{
		return default;
	}
}
