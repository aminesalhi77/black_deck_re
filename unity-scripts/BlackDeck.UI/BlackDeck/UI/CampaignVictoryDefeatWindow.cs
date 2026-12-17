using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class CampaignVictoryDefeatWindow : StageVictoryDefeatWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGoPreBattle_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public CampaignVictoryDefeatWindow _003C_003E4__this;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWaitPreBattle_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CampaignVictoryDefeatWindow _003C_003E4__this;

		public CancellationToken token;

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
	[Space]
	private SubscribeButton subscribeButton;

	[SerializeField]
	private XPBoostMapButton xpBoostButton;

	[SerializeField]
	[Space]
	protected CampaignStarsPanel starsPanel;

	[SerializeField]
	protected CanvasGroup starsInfoButton;

	private IFeatureRank _featureRank;

	protected override void OnOpen()
	{
	}

	public override void OnBack()
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void OnContinueButtonClick()
	{
	}

	public void OnInfoButtonClick()
	{
	}

	protected override void OnRepeatButtonClick()
	{
	}

	[AsyncStateMachine(typeof(_003CGoPreBattle_003Ed__12))]
	private UniTaskVoid GoPreBattle(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitPreBattle_003Ed__13))]
	private UniTaskVoid WaitPreBattle(CancellationToken token)
	{
		return default;
	}

	protected override void UpTimeScale()
	{
	}

	protected override void AnimationStage6()
	{
	}

	protected override void SetupButtons()
	{
	}

	protected override void SetupAdReward(bool isChangeState)
	{
	}
}
