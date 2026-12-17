using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Battle;

public class BattleLogicsAutoplay : IBattleLogicsAutoplay
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartAutoplay_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogicsAutoplay _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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

	[CompilerGenerated]
	private Action m_OnBattleSpeedChanged;

	private const int MAX_BATTLE_SPEED = 3;

	private readonly BattleLogics _controller;

	private bool _useX2SpeedByDefault;

	private int _defaultAutoPlayStartSpeed;

	private CancellationTokenSource _battleCancelationToken;

	private readonly IFeatureAutoGrinding _featureAutoGrinding;

	private readonly IFeatureSettings _featureSettings;

	private int _currentBattleSpeed;

	private UniTask _autoPlayTask;

	private bool _isCheatSpeedEnabled;

	public bool AutoPlayEnable { get; private set; }

	public event Action OnBattleSpeedChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public BattleLogicsAutoplay(BattleLogics controller)
	{
	}

	public void Setup()
	{
	}

	public void RestorePlayerSettings()
	{
	}

	[AsyncStateMachine(typeof(_003CStartAutoplay_003Ed__20))]
	private UniTask StartAutoplay()
	{
		return default;
	}

	public void Reset()
	{
	}

	public void StopAutoplay()
	{
	}

	public void CancelAutoplay()
	{
	}

	public void BlockAutoplay()
	{
	}

	public void SetStateAutoplayButton(bool state, bool animation = true, bool sendAnalytics = true)
	{
	}

	private void SetStateSpeedButton(int battleSpeed, bool sendAnalytics = true)
	{
	}

	private int GetDisplayableSpeed(int battleSpeed)
	{
		return 0;
	}

	public int GetDisplayableSpeed()
	{
		return 0;
	}

	public int GetBattleSpeed()
	{
		return 0;
	}

	public void OnAutoplayButtonClick()
	{
	}

	public void OnXSpeedButtonClick()
	{
	}
}
