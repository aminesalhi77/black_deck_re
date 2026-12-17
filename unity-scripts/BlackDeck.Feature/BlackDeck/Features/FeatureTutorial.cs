using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public sealed class FeatureTutorial : FeatureBase, IFeatureTutorial, IFeature, IFeatureLateUpdate
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCheatSkipTutorial_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IConfigTutorialStage beforeThis;

		public bool isOnlyMain;

		public FeatureTutorial _003C_003E4__this;

		public CancellationToken token;

		private UniTask<BlackDeck.Tutorial.DataRequestTutorialCheatComplete>.Awaiter _003C_003Eu__1;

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
	private struct _003COnClickBackground_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTutorial _003C_003E4__this;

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
	private struct _003COnClickItem_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTutorial _003C_003E4__this;

		public string id;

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

	private static readonly ILogger Logger;

	private readonly List<FeatureTutorialStage> _stages;

	private FeatureTutorialStage _activeStage;

	private IFeatureApplication _featureApplication;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureMissions _featureMissions;

	private IFeaturePlayer _featurePlayer;

	private IFeatureGuilds _featureGuilds;

	[CompilerGenerated]
	private Action<IFeatureTutorialStage> m_OnStageStart;

	[CompilerGenerated]
	private Action<IFeatureTutorialStep> m_OnStepStart;

	[CompilerGenerated]
	private Action<IFeatureTutorialStage> m_OnStageComplete;

	public bool IsComplete => false;

	public bool IsCompleteMain => false;

	public bool IsCompleteFirstStage => false;

	public bool IsCompleteSecondStage => false;

	public ConfigEnums.OverrideCardItemId OverrideCardItemId => ConfigEnums.OverrideCardItemId.None;

	public event Action<IFeatureTutorialStage> OnStageStart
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

	public event Action<IFeatureTutorialStep> OnStepStart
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

	public event Action<IFeatureTutorialStage> OnStageComplete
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

	public void Initialize(IReadOnlyList<IConfigTutorialStage> stages)
	{
	}

	public override void OnDispose()
	{
	}

	public bool IsCompleteStage(string stageName)
	{
		return false;
	}

	public IFeatureTutorialStage GetStageThatCanRun(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null)
	{
		return null;
	}

	public IFeatureTutorialStage StageTrigger(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null)
	{
		return null;
	}

	public IFeatureTutorialStage? StageActive()
	{
		return null;
	}

	public void StageCancel()
	{
	}

	public void StageComplete()
	{
	}

	[AsyncStateMachine(typeof(_003COnClickBackground_003Ed__35))]
	public UniTask OnClickBackground(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnClickItem_003Ed__36))]
	public UniTask OnClickItem(string id, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCheatSkipTutorial_003Ed__37))]
	public UniTask CheatSkipTutorial(IConfigTutorialStage beforeThis, bool isOnlyMain, CancellationToken token)
	{
		return default;
	}

	public bool IsNeedReturnToMainMenu()
	{
		return false;
	}

	public void SetCompleteStage(string stageId)
	{
	}

	public void OnLateUpdate()
	{
	}

	private void StepStart(IFeatureTutorialStep step)
	{
	}

	private void OnGuildLeave()
	{
	}

	private void OnRoleChanged(bool isPromoted)
	{
	}
}
