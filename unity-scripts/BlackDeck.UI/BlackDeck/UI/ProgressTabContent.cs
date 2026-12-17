using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class ProgressTabContent : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public ProgressTabContent _003C_003E4__this;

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

	[SerializeField]
	private EffectScroll scrollRect;

	[SerializeField]
	private Transform rewardsRoot;

	private readonly List<ProgressItem> _progressRewards;

	private ProgressItem _currentReward;

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__6))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	private IReadOnlyList<IDataModelItem> GetRewardProgressForRank(int rank)
	{
		return null;
	}
}
