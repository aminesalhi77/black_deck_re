using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public abstract class StageVictoryDefeatWindow : VictoryDefeatWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CButtonsDelay_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public StageVictoryDefeatWindow _003C_003E4__this;

		public CancellationToken token;

		public bool isAdReward;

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

		public StageVictoryDefeatWindow _003C_003E4__this;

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
	private struct _003COnBackButtonClick_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public StageVictoryDefeatWindow _003C_003E4__this;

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
	private struct _003CStartBattle_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public StageVictoryDefeatWindow _003C_003E4__this;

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
	private struct _003CWaitBack_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public StageVictoryDefeatWindow _003C_003E4__this;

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
	protected CardUIUpgradeAfterBattleContainer cardUIUpgradeAfterBattleContainer;

	[Space]
	[SerializeField]
	protected GameObject continueButton;

	[SerializeField]
	protected GameObject continueDisabledButton;

	[SerializeField]
	protected GameObject backButton;

	[SerializeField]
	protected GameObject replayButton;

	[SerializeField]
	protected GameObject additionalButtons;

	protected VictoryDefeatWindowData _windowData;

	protected bool _isBackButtonDisabled;

	protected bool _isReplayButtonDisabled;

	protected override void OnOpen()
	{
	}

	public override void OnBack()
	{
	}

	[AsyncStateMachine(typeof(_003COnBackButtonClick_003Ed__11))]
	protected UniTaskVoid OnBackButtonClick(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitBack_003Ed__12))]
	private UniTask WaitBack(CancellationToken token)
	{
		return default;
	}

	protected virtual void OnContinueButtonClick()
	{
	}

	protected virtual void OnRepeatButtonClick()
	{
	}

	protected override void AnimationStage7()
	{
	}

	protected abstract void SetupButtons();

	protected override void ResetWindow()
	{
	}

	protected override void OnClose()
	{
	}

	[AsyncStateMachine(typeof(_003CStartBattle_003Ed__19))]
	protected UniTask StartBattle(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CContinueButtonDelay_003Ed__20))]
	protected UniTask ContinueButtonDelay(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CButtonsDelay_003Ed__21))]
	protected UniTask ButtonsDelay(bool isAdReward, CancellationToken token)
	{
		return default;
	}

	protected void EnableButtons(bool isAdReward)
	{
	}
}
