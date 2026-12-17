using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ArenaVictoryDefeatWindow : VictoryDefeatWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CContinue_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ArenaVictoryDefeatWindow _003C_003E4__this;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CContinueButtonDelay_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArenaVictoryDefeatWindow _003C_003E4__this;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWaitHide_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ArenaVictoryDefeatWindow _003C_003E4__this;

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

	[Header("Additional fields")]
	[SerializeField]
	private LeaderboardRankPanel panelEnemy;

	[SerializeField]
	private LeaderboardRankPanel panelUser;

	[SerializeField]
	[Space]
	private GameObject continueButton;

	[SerializeField]
	protected TextMeshProUGUI continueButtonText;

	private IFeatureArena _featureArena;

	public bool IsWaitContinue { get; set; }

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void AfterOpen()
	{
	}

	public override void OnBack()
	{
	}

	protected virtual void OnContinueButtonClick()
	{
	}

	[AsyncStateMachine(typeof(_003CContinue_003Ed__14))]
	private UniTaskVoid Continue(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitHide_003Ed__15))]
	private UniTaskVoid WaitHide(CancellationToken token)
	{
		return default;
	}

	protected override void ResetWindow()
	{
	}

	protected override void AnimationStage7()
	{
	}

	protected override void SetupAdReward(bool isChangeState)
	{
	}

	private void SetupContunieButton()
	{
	}

	[AsyncStateMachine(typeof(_003CContinueButtonDelay_003Ed__20))]
	private UniTask ContinueButtonDelay(CancellationToken token)
	{
		return default;
	}
}
