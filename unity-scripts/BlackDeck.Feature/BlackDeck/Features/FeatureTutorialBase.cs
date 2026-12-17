using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public abstract class FeatureTutorialBase<TConfig> where TConfig : notnull, IConfigTutorialBase
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWait_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTutorialBase<TConfig> _003C_003E4__this;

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

	protected readonly IFeatureApplication FeatureApplication;

	protected readonly IFeatureCardAbilityUpgrade FeatureCardAbilityUpgrade;

	protected readonly IFeatureGuilds FeatureGuilds;

	protected readonly IFeatureGuildWar FeatureGuildWar;

	protected readonly IFeatureDecks FeatureDecks;

	protected readonly IFeatureAutoEquipDeck FeatureAutoEquipDeck;

	protected readonly IFeatureCardCollection FeatureCardCollection;

	protected readonly IFeatureTutorialCustom FeatureTutorialCustom;

	protected readonly DataFeatureRank DataFeatureRank;

	public TConfig Config { get; }

	public bool IsRunning { get; private set; }

	public bool IsComplete { get; private set; }

	protected FeatureTutorialBase(TConfig config, bool isComplete)
	{
	}

	public virtual void Began()
	{
	}

	public virtual void Cancel()
	{
	}

	public virtual void Complete()
	{
	}

	public virtual bool CanRun(TutorialPlace place, TutorialPhase phase, int turn, int battleStag, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards)
	{
		return false;
	}

	[AsyncStateMachine(typeof(FeatureTutorialBase<>._003CWait_003Ed__25))]
	public UniTask Wait(CancellationToken token)
	{
		return default;
	}
}
