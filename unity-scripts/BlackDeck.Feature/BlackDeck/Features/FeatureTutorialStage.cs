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

public sealed class FeatureTutorialStage : FeatureTutorialBase<IConfigTutorialStage>, IFeatureTutorialStage
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnClickBackground_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTutorialStage _003C_003E4__this;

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

		public FeatureTutorialStage _003C_003E4__this;

		public string itemId;

		public CancellationToken token;

		private IEnumerator<IConfigTutorialItem> _003C_003E7__wrap1;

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
	private struct _003COnStepComplete_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTutorialStage _003C_003E4__this;

		public CancellationToken token;

		public bool skip;

		private TutorialPhase _003Cphase_003E5__2;

		private int _003Cturn_003E5__3;

		private int _003CbattleStage_003E5__4;

		private int _003Crank_003E5__5;

		private int _003ClastStage_003E5__6;

		private string _003CclaimedMission_003E5__7;

		private IEnumerable<IDataModelMission> _003CnotClaimedMissions_003E5__8;

		private IEnumerable<IDataModelMission> _003CnotCompleteMissions_003E5__9;

		private IReadOnlyList<IDeckCard> _003Ccards_003E5__10;

		private FeatureTutorialStep _003Cstep_003E5__11;

		private bool _003CforceComplete_003E5__12;

		private FeatureTutorialStep _003CcompleteStep_003E5__13;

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
	private struct _003CPauseBattle_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float secondsDelay;

		public CancellationToken token;

		public FeatureTutorialStage _003C_003E4__this;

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
	private struct _003CStageTrigger_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTutorialStage _003C_003E4__this;

		public TutorialPlace place;

		public TutorialPhase phase;

		public CancellationToken token;

		public bool isFirst;

		public int turn;

		public int battleStage;

		public int rank;

		public int lastStage;

		public string claimedMission;

		public bool isBanned;

		public IEnumerable<IDataModelMission> notClaimedMissions;

		public IEnumerable<IDataModelMission> notCompleteMissions;

		public IReadOnlyList<IDeckCard> playerCards;

		private UniTask.Awaiter _003C_003Eu__1;

		private FeatureTutorialStep _003Cstep_003E5__2;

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
	private static Action<IFeatureTutorialStep> m_OnStepStart;

	private readonly List<FeatureTutorialStep> _steps;

	private FeatureTutorialStep _stepActive;

	private FeatureTutorialStep _stepWait;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureMissions _featureMissions;

	private IFeaturePlayer _featurePlayer;

	private IFeatureTutorialCustom _featureTutorialCustom;

	private float _timescalePrevious;

	private const float TIMESCALE_PAUSE = 0f;

	public IFeatureTutorialStep StepActive => null;

	public IReadOnlyList<FeatureTutorialStep> Steps => null;

	public bool IsMain => false;

	public bool IsStarted { get; private set; }

	public string Name { get; private set; }

	public static event Action<IFeatureTutorialStep> OnStepStart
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

	public FeatureTutorialStage(IConfigTutorialStage stageConfig, bool isComplete)
		: base((IConfigTutorialStage)null, false)
	{
	}

	public override void Began()
	{
	}

	public override void Complete()
	{
	}

	public override void Cancel()
	{
	}

	public void Reset()
	{
	}

	private List<TutorialItem> GetItems()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CStageTrigger_003Ed__32))]
	public UniTask StageTrigger(TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards, bool isFirst, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CPauseBattle_003Ed__33))]
	private UniTask PauseBattle(float secondsDelay, CancellationToken token)
	{
		return default;
	}

	public override bool CanRun(TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003COnClickBackground_003Ed__35))]
	public UniTask OnClickBackground(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnClickItem_003Ed__36))]
	public UniTask OnClickItem(string itemId, CancellationToken token)
	{
		return default;
	}

	public void CurrentStepComplete()
	{
	}

	private bool FirstStepCanRun(FeatureTutorialStep step, TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003COnStepComplete_003Ed__39))]
	private UniTask OnStepComplete(bool skip, CancellationToken token)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}
}
