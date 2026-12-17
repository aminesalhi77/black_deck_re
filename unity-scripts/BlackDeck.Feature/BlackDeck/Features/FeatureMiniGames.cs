using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureMiniGames : FeatureBase, IFeatureMiniGames, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCompleteMiniGame_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IMinigameLogs logs;

		public FeatureMiniGames _003C_003E4__this;

		public IReadOnlyList<IDataModelItem> loot;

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
	private struct _003CDefeatMiniGame_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IMinigameLogs logs;

		public IConfigMiniGame gameConfig;

		public CancellationToken token;

		public FeatureMiniGames _003C_003E4__this;

		private WindowDataDefeatMiniGame _003CwindowData_003E5__2;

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

	[CompilerGenerated]
	private Action<bool> m_OnComplete;

	private IFeatureCampaign _featureCampaign;

	public MiniGameMode Mode { get; private set; }

	public bool IsLoadingGame { get; private set; }

	public IReadOnlyList<IDataModelMission> BattlePuzzlesMissions => null;

	public int AvailableBattlePuzzles => 0;

	public IConfigBattlePuzzle NextBattlePuzzles => null;

	public bool IsTutorialFingerBattlePuzzle => false;

	public bool IsBattlePuzzlesActive => false;

	public event Action<bool> OnComplete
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

	public override void OnInitialized()
	{
	}

	public IReadOnlyList<IDataModelItem> GetReward(IConfigMiniGame configMiniGame)
	{
		return null;
	}

	public void PlayMiniGame(MiniGameMode mode, bool isLoading, bool isTutorial)
	{
	}

	public UniTask CompleteMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCompleteMiniGame_003Ed__26))]
	public UniTask CompleteMiniGame(IReadOnlyList<IDataModelItem> loot, IMinigameLogs logs, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDefeatMiniGame_003Ed__27))]
	public UniTask<bool> DefeatMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token)
	{
		return default;
	}

	public void LeaveMiniGame()
	{
	}
}
