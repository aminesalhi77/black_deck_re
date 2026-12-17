using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.Features;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck;

public class FeatureBattlePass : FeatureBase, IFeatureBattlePass, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimAllProcess_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattlePass _003C_003E4__this;

		public CancellationToken token;

		private int _003ClastLevel_003E5__2;

		private List<IDataModelItem> _003Crewards_003E5__3;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

		private int _003Ci_003E5__4;

		private List<IDataModelMission>.Enumerator _003C_003E7__wrap4;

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
	private struct _003CClaimProcess_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattlePass _003C_003E4__this;

		public IDataModelMission mission;

		public CancellationToken token;

		public int level;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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
	private struct _003CClaimProcess_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public FeatureBattlePass _003C_003E4__this;

		public IReadOnlyCollection<IDataModelMission> missions;

		public CancellationToken token;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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
	private sealed class _003CGetUnclaimedMissions_003Ed__78 : IEnumerable<IDataModelMission>, IEnumerable, IEnumerator<IDataModelMission>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IDataModelMission _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private int startIndex;

		public int _003C_003E3__startIndex;

		public FeatureBattlePass _003C_003E4__this;

		private int endIndex;

		public int _003C_003E3__endIndex;

		private int _003Ci_003E5__2;

		private List<IDataModelMission>.Enumerator _003C_003E7__wrap2;

		IDataModelMission IEnumerator<IDataModelMission>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetUnclaimedMissions_003Ed__78(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IDataModelMission> IEnumerable<IDataModelMission>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupSeason_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattlePass _003C_003E4__this;

		public CancellationToken token;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<AddOfferRequest>.Awaiter _003C_003Eu__2;

		private UniTask<DataBattlePassInitRequest>.Awaiter _003C_003Eu__3;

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
	private struct _003CUpdateTournamentData_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureBattlePass _003C_003E4__this;

		public int income;

		public SourceData source;

		public CancellationToken token;

		private UniTask<DataBattlePassTournamentUpdateRequest>.Awaiter _003C_003Eu__1;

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
	private Action<string> m_OnExpReceived;

	[CompilerGenerated]
	private Action<string> m_OnPassPurchased;

	[CompilerGenerated]
	private Action<string> m_OnSeasonStarted;

	[CompilerGenerated]
	private Action<string> m_OnSeasonFinished;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureIAP _featureIAP;

	private IFeatureOffers _featureOffers;

	private IFeatureMissions _featureMissions;

	private IFeatureRewards _featureRewards;

	private DataFeatureBattlePass _dataFeatureBattlePass;

	private IDataOfferActive _defaultOffer;

	private IDataOfferActive _premiumOffer;

	public IConfigLiveOpsEvent? TournamentConfig
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	private IDataModelLiveOps? TournamentData
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IConfigLiveOpsEvent? SeasonConfig
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	private IDataModelLiveOps? SeasonData
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int CurrentLevel
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public bool IsDefaultPass
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool IsPremiumPass
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public IReadOnlyDictionary<int, List<IDataModelMission>> MissionsByLevel => null;

	public int FirstBonusLevel => 0;

	public int RewardPanelLevel => 0;

	public event Action<string> OnExpReceived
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

	public event Action<string> OnPassPurchased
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

	public event Action<string> OnSeasonStarted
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

	public event Action<string> OnSeasonFinished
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

	public void InvokeExpReceivedEvent(int count, SourceData source, IGameRandom random)
	{
	}

	public void Initialize()
	{
	}

	public void ShowPremiumOfferPopUp()
	{
	}

	public void ShowDefaultOfferPopUp()
	{
	}

	public float GetCurrentLevelProgress()
	{
		return 0f;
	}

	public IEventTime GetEventTime()
	{
		return null;
	}

	public bool IsDisplayMode()
	{
		return false;
	}

	public bool IsActive()
	{
		return false;
	}

	public bool IsOfferAvailable(string offerId)
	{
		return false;
	}

	private bool IsCompleted()
	{
		return false;
	}

	public int GetPoints()
	{
		return 0;
	}

	public int GetLevelPoints()
	{
		return 0;
	}

	public int GetMaxLevel()
	{
		return 0;
	}

	public int GetNextRewardIndex()
	{
		return 0;
	}

	public int GetLevelRewardIndex(int index)
	{
		return 0;
	}

	public IReadOnlyList<IDataModelMission> GetUncollectedMissions()
	{
		return null;
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	private void TournamentUpdateHandler(IEventBase eventBase)
	{
	}

	public string GetSeasonName()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CClaimProcess_003Ed__67))]
	public UniTask ClaimProcess(IDataModelMission mission, int level, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CClaimAllProcess_003Ed__68))]
	public UniTask ClaimAllProcess(CancellationToken token)
	{
		return default;
	}

	public IEnumerable<IDataModelMission> GetUnclaimedMissions()
	{
		return null;
	}

	public bool IsTournamentActive()
	{
		return false;
	}

	public bool IsTournamentUnlocked()
	{
		return false;
	}

	public IConfigLiveOpsEvent GetSeasonByTournamentId(string tournamentId)
	{
		return null;
	}

	public bool IsLootContainsCardSkin(string cardSkinId)
	{
		return false;
	}

	public int GetAlertCount()
	{
		return 0;
	}

	public int GetTournamentAlertCount()
	{
		return 0;
	}

	private void SetSeasonConfig(IConfigLiveOpsEvent? eventConfig = null)
	{
	}

	[AsyncStateMachine(typeof(_003CClaimProcess_003Ed__77))]
	private UniTask<IReadOnlyList<IDataModelItem>> ClaimProcess(IReadOnlyCollection<IDataModelMission> missions, CancellationToken token)
	{
		return default;
	}

	[IteratorStateMachine(typeof(_003CGetUnclaimedMissions_003Ed__78))]
	private IEnumerable<IDataModelMission> GetUnclaimedMissions(int startIndex, int endIndex)
	{
		return null;
	}

	private void OnProductPurchased(NetworkInventoryItem? product)
	{
	}

	private void OnLiveOpsStatusChanged(string id)
	{
	}

	private void CreateMissionsDictionary()
	{
	}

	private void AddNotNullValue(List<IDataModelMission> rewards, IDataModelMission mission)
	{
	}

	[AsyncStateMachine(typeof(_003CSetupSeason_003Ed__83))]
	private UniTask SetupSeason(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUpdateTournamentData_003Ed__84))]
	private UniTask UpdateTournamentData(int income, SourceData source, CancellationToken token)
	{
		return default;
	}
}
