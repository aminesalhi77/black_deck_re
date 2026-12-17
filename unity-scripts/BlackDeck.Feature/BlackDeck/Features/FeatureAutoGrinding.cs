using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureAutoGrinding : FeatureBase, IFeatureAutoGrinding, IFeature
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass62_0
	{
		public bool full;

		public FeatureAutoGrinding _003C_003E4__this;

		public string place;

		internal bool _003CStartBattle_003Eb__1()
		{
			return false;
		}

		internal bool _003CStartBattle_003Eb__2()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCampaignInstantBattles_003Ed__88 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureAutoGrinding _003C_003E4__this;

		public int count;

		public CancellationToken token;

		private CampaignFinishBattleRequest _003CcampaignFinishBattleRequest_003E5__2;

		private UniTask<CampaignFinishBattleRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CDungeonsInstantBattles_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureAutoGrinding _003C_003E4__this;

		public int count;

		public CancellationToken token;

		private DungeonsFinishBattleRequest _003CdungeonsFinishBattleRequest_003E5__2;

		private UniTask<DungeonsFinishBattleRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CInstantBattles_003Ed__86 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureAutoGrinding _003C_003E4__this;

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
	private struct _003CStartBattle_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool full;

		public FeatureAutoGrinding _003C_003E4__this;

		public string place;

		public bool isUI;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass62_0 _003C_003E8__1;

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
	private struct _003CStartGrinding_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureAutoGrinding _003C_003E4__this;

		public bool full;

		public bool isUI;

		public CancellationToken token;

		public string place;

		private AutoGrindingBattleRequest _003Crequest_003E5__2;

		private UniTask<AutoGrindingBattleRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CTryAutoRefillStamina_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureAutoGrinding _003C_003E4__this;

		public IFeaturePreBattleWindows featurePreBattleWindows;

		public int staminaCost;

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
	private struct _003CTryStartGrinding_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public bool full;

		public FeatureAutoGrinding _003C_003E4__this;

		public CancellationToken token;

		public bool isUI;

		private int _003CstaminaCost_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private IConfigDungeonChapter _003Cchapter_003E5__3;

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

	private IFeatureBattle _featureBattle;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureApplication _featureApplication;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureDecks _featureDecks;

	private IFeatureRewards _featureRewards;

	private IFeatureAdInterstitial _featureAdInterstitial;

	private IFeatureCampaign _featureCampaign;

	private IFeatureDungeons _featureDungeons;

	private bool _waitAdInterstitial;

	private static readonly List<int> BaseEquipmentsRankParams;

	private bool _dontStopFightIfDefeat;

	private bool _dontStopFightIfMaxLevel;

	private bool _autoRefillStamina;

	private readonly List<int> _equipmentsRankParams;

	private int _battleSettingCount;

	private int _battleCount;

	private int _battleCompleteCount;

	private int _battleWinsCount;

	private int _battleLosesCount;

	private readonly List<IDeckCard> _cards;

	private readonly List<IDataModelItem> _levelLoot;

	private readonly Dictionary<string, ICardLevelProgress> _cardUpgradeProgresses;

	public AutoGrindingState State { get; private set; }

	public bool IsActiveGrindingState => false;

	public bool DontStopFightIfDefeat
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool DontStopFightIfMaxLevel
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool AutoRefillStamina
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int BattleSettingCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int BattleCount => 0;

	public int BattleCompleteCount => 0;

	public int BattleWinsCount => 0;

	public int BattleLosesCount => 0;

	public IReadOnlyList<int> EquipmentsRankParams => null;

	public IReadOnlyList<IDeckCard> Cards => null;

	public IReadOnlyList<IDataModelItem> LevelLoot => null;

	public IReadOnlyDictionary<string, ICardLevelProgress> CardUpgradeProgresses => null;

	public override void OnInitialized()
	{
	}

	public bool StateEquipmentsRankParam(int param)
	{
		return false;
	}

	private void NormalizeBattleSettingCount()
	{
	}

	public void SetEquipmentsRankParams(int param)
	{
	}

	public void SetEquipmentsRankParamsMin()
	{
	}

	public void SetEquipmentsRankParamsMax()
	{
	}

	public void ResetParameters()
	{
	}

	public int GetSkipTicketCount()
	{
		return 0;
	}

	public int GetStaminaCount()
	{
		return 0;
	}

	public int GetStaminaCostByMode()
	{
		return 0;
	}

	public int GetFullStaminaCostByMode(int battleCount)
	{
		return 0;
	}

	public bool IsPossibleStart()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CTryStartGrinding_003Ed__60))]
	public UniTask<int> TryStartGrinding(bool full, bool isUI, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CStartGrinding_003Ed__61))]
	private UniTask StartGrinding(string place, bool full, bool isUI, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CStartBattle_003Ed__62))]
	private UniTask StartBattle(string place, bool full, bool isUI, CancellationToken token)
	{
		return default;
	}

	private void OnAfterInterstitial()
	{
	}

	private void StartGrinding()
	{
	}

	private void FinishGrinding()
	{
	}

	public List<IDataModelItem> AutoSellEquipment(IReadOnlyList<IDataModelItem> loot, IReadOnlyList<int> itemRanks)
	{
		return null;
	}

	private void OnAutoGrindingResult()
	{
	}

	public void TryContinueGrinding(bool isShowStateWindow = true)
	{
	}

	public void TryStopGrinding()
	{
	}

	public void TryCancelGrindingOnClickAutoPlay()
	{
	}

	public void OnBattleVictory()
	{
	}

	public void OnBattleDefeat()
	{
	}

	public void TryCancelGrindingOnAllCardMaxLevel()
	{
	}

	[AsyncStateMachine(typeof(_003CTryAutoRefillStamina_003Ed__74))]
	private UniTask TryAutoRefillStamina(IFeaturePreBattleWindows featurePreBattleWindows, int staminaCost, CancellationToken token)
	{
		return default;
	}

	public void SaveBattleData(IReadOnlyList<IDataModelItem> loot, CampaignFinishBattleRequest request)
	{
	}

	public void SaveBattleData(DungeonsFinishBattleRequest request)
	{
	}

	[AsyncStateMachine(typeof(_003CInstantBattles_003Ed__86))]
	public UniTask InstantBattles(CancellationToken token)
	{
		return default;
	}

	private void SaveBattleCardUpgradeProgresses(Dictionary<string, ICardLevelProgress> progresses)
	{
	}

	[AsyncStateMachine(typeof(_003CCampaignInstantBattles_003Ed__88))]
	private UniTask CampaignInstantBattles(int count, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDungeonsInstantBattles_003Ed__89))]
	private UniTask DungeonsInstantBattles(int count, CancellationToken token)
	{
		return default;
	}

	private IReadOnlyList<IDeckCard> GetSelectDeckCards()
	{
		return null;
	}

	private void SendSkipBattleStart()
	{
	}
}
