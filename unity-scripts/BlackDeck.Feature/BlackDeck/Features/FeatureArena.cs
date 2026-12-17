using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureArena : FeatureBase, IFeatureArena, IFeature
{
	private class SendGroup
	{
		public List<string> Ids;

		public List<bool> ExсludeCardsAttack;

		public List<bool> ExсludeCardsDefend;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimLeagueReward_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LeagueReward> _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public DataTypes.Leagues league;

		public bool isAutoClaim;

		public CancellationToken token;

		private DataRequestArenaClaimReward _003CclaimRewardRequest_003E5__2;

		private UniTask<DataRequestArenaClaimReward>.Awaiter _003C_003Eu__1;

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
	private struct _003CClaimMissionsRewards_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public CancellationToken token;

		private DataRequestArenaMissionsRewardsClaim _003Crequest_003E5__2;

		private UniTask<DataRequestArenaMissionsRewardsClaim>.Awaiter _003C_003Eu__1;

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
	private struct _003CClearNewDefenseLogCount_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public CancellationToken token;

		private UniTask<DataRequestArenaClearNewDefense>.Awaiter _003C_003Eu__1;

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
	private struct _003CGetPlayerInfo_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public (IEnumerable<IDataModelArenaPlayer> collection, bool excludeCardsAttack, bool excludeCardsDefend)[] players;

		public CancellationToken token;

		private List<SendGroup> _003Cgroups_003E5__2;

		private int _003Ci_003E5__3;

		private SendGroup _003CsendGroup_003E5__4;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultArenaInfo>>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestArenaInfo>.Awaiter _003C_003Eu__2;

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
	private struct _003CInit_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public CancellationToken token;

		private IDataModelTimers _003Ctimers_003E5__2;

		private IDataModelArena _003Carena_003E5__3;

		private IDataModelArenaInfo _003CarenaInfo_003E5__4;

		private DataRequestArenaBattleComplete _003Crequest_003E5__5;

		private DataRequestArenaGameLoaded _003CrequestArenaGameLoaded_003E5__6;

		private UniTask<DataRequestArenaBattleComplete>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private UniTask<DataRequestArenaGameLoaded>.Awaiter _003C_003Eu__3;

		private UniTask.Awaiter _003C_003Eu__4;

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
	private struct _003CInitialize_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public CancellationToken token;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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
	private struct _003COnBattleBegan_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public CancellationToken token;

		private DataRequestArenaBattleBegan _003Crequest_003E5__2;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestArenaBattleBegan>.Awaiter _003C_003Eu__2;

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
	private struct _003COnBattleComplete_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public bool isWin;

		public bool haveDeadCards;

		public int foilCards;

		public CancellationToken token;

		public bool isEnemyFirst;

		public bool isLeave;

		private int _003CcupsDelta_003E5__2;

		private DataRequestArenaBattleComplete _003Crequest_003E5__3;

		private ArenaVictoryDefeatWindow _003CvictoryWindow_003E5__4;

		private string _003CarenaListId_003E5__5;

		private UniTask<DataRequestArenaBattleComplete>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private UniTask<bool>.Awaiter _003C_003Eu__3;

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
	private struct _003COnEnemyPressLeaders_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public IDataModelArenaPlayer arenaPlayer;

		public NetworkGuildInfo guildInfo;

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
	private struct _003COnEnemyPressLog_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public IDataModelArenaPlayer arenaPlayer;

		public NetworkGuildInfo guildInfo;

		public bool attackDeck;

		public IDataModelArenaLog log;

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
	private struct _003COnPlayerRankChanged_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public int rank;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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
	private struct _003CRefreshArena_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public DataRequestArenaBattleComplete requestArenaBattle;

		public bool autoRefresh;

		public bool refreshEnemies;

		public CancellationToken token;

		public string refreshType;

		private bool _003CshowPreloader_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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
	private struct _003CRefreshArenaWithBotPreset_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public DataRequestArenaBattleComplete requestArenaBattle;

		public CancellationToken token;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultArenaRefresh>>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestArenaRefreshBotPreset>.Awaiter _003C_003Eu__2;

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
	private struct _003CRefreshArenaWithEnemy_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public bool refreshEnemy;

		public DataRequestArenaBattleComplete requestArenaBattle;

		public CancellationToken token;

		public bool autoRefresh;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultArenaRefresh>>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestArenaRefresh>.Awaiter _003C_003Eu__2;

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
	private struct _003CRefreshEnemies_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public CancellationToken cancellationToken;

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
	private struct _003CRefreshProfileEnemies_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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
	private struct _003CRequestCheckArenaDefense_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public CancellationToken token;

		private UniTask<DataRequestArenaCheckDefense>.Awaiter _003C_003Eu__1;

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
	private struct _003CShowArenaWindow_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IBaseWindow> _003C_003Et__builder;

		public FeatureArena _003C_003E4__this;

		public int beginTab;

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
	private Action<bool> m_OnArenaChanged;

	private IFeatureApplication _featureApplication;

	private IFeatureTimer _featureTimer;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureBattle _featureBattle;

	private IFeatureMissions _featureMissions;

	private IFeatureAdInterstitial _featureAdInterstitial;

	private IFeatureGuilds _featureGuilds;

	private IFeaturePossibleLoot _featurePossibleLoot;

	private IFeatureGuildWar _featureGuildWar;

	private DataFeatureArena _dataFeatureArena;

	private DataFeatureRank _dataFeatureRank;

	private bool _waitAdInterstitial;

	private DataTypes.Leagues _oldLeague;

	private float _lastRefreshTime;

	public IDataModelArenaPlayer Player => null;

	public IDataModelArenaPlayer EnemySelected { get; private set; }

	public int NewDefenceLogCount { get; private set; }

	public bool IsPresetBattlesCompleted => false;

	public IFeatureArena.InitStatus InitializeStatus { get; private set; }

	public bool IsPaidRefresh => false;

	public DataTypes.Leagues NewLeague { get; set; }

	public event Action<bool> OnArenaChanged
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

	public override void OnDispose()
	{
	}

	[AsyncStateMachine(typeof(_003CShowArenaWindow_003Ed__34))]
	public UniTask<IBaseWindow> ShowArenaWindow(int beginTab = 0)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnPlayerRankChanged_003Ed__35))]
	private void OnPlayerRankChanged(int rank)
	{
	}

	public IReadOnlyList<IDataModelArenaPlayer> GetEnemies(Func<IDataModelArenaPlayer, bool> predicate = null)
	{
		return null;
	}

	public IReadOnlyList<IDataModelArenaPlayer> GetLeaderboards(Func<IDataModelArenaPlayer, bool> predicate = null)
	{
		return null;
	}

	public bool EqualsLeaderboards(IReadOnlyList<IDataModelArenaPlayer> leaderboards1, IReadOnlyList<IDataModelArenaPlayer> leaderboards2)
	{
		return false;
	}

	public NetworkGuildInfo GetGuildInfo(string playerId)
	{
		return null;
	}

	public IReadOnlyList<IDataModelArenaLog> GetLogs(Func<IDataModelArenaLog, bool> predicate = null)
	{
		return null;
	}

	public DateTime GetTimeRanking()
	{
		return default;
	}

	private static bool IsValidEnemies(IDataModelArena arena, IDataModelArenaInfo arenaInfo)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__49))]
	public UniTask<bool> Initialize(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRequestCheckArenaDefense_003Ed__50))]
	public UniTask<bool> RequestCheckArenaDefense(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRefreshEnemies_003Ed__52))]
	public UniTask<bool> RefreshEnemies(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRefreshArena_003Ed__53))]
	public UniTask<bool> RefreshArena(bool autoRefresh, bool refreshEnemies, DataRequestArenaBattleComplete requestArenaBattle, string refreshType, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRefreshProfileEnemies_003Ed__54))]
	private UniTask RefreshProfileEnemies(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRefreshArenaWithEnemy_003Ed__55))]
	private UniTask<bool> RefreshArenaWithEnemy(bool autoRefresh, bool refreshEnemy, DataRequestArenaBattleComplete requestArenaBattle, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRefreshArenaWithBotPreset_003Ed__56))]
	private UniTask<bool> RefreshArenaWithBotPreset(DataRequestArenaBattleComplete requestArenaBattle, CancellationToken token)
	{
		return default;
	}

	private static void AddPlayerIdToGroups(ICollection<SendGroup> groups, string id, bool excludeCardsAttack, bool excludeCardsDefend)
	{
	}

	[AsyncStateMachine(typeof(_003CGetPlayerInfo_003Ed__59))]
	private static UniTask GetPlayerInfo((IEnumerable<IDataModelArenaPlayer> collection, bool excludeCardsAttack, bool excludeCardsDefend)[] players, CancellationToken token)
	{
		return default;
	}

	public bool IsWin(IDataModelArenaPlayer enemy)
	{
		return false;
	}

	public int GetScore(bool isWin, int playerRating, int enemyRating, DataTypes.Leagues league)
	{
		return 0;
	}

	public void OnEnemyPressBattle(IDataModelArenaPlayer arenaPlayer)
	{
	}

	[AsyncStateMachine(typeof(_003COnEnemyPressLeaders_003Ed__63))]
	public UniTask OnEnemyPressLeaders(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnEnemyPressLog_003Ed__64))]
	public UniTask OnEnemyPressLog(IDataModelArenaPlayer arenaPlayer, bool attackDeck, IDataModelArenaLog log, NetworkGuildInfo guildInfo, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnBattleBegan_003Ed__65))]
	public UniTask OnBattleBegan(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnBattleComplete_003Ed__66))]
	public UniTask OnBattleComplete(bool isWin, bool isLeave, bool haveDeadCards, int foilCards, bool isEnemyFirst, CancellationToken token)
	{
		return default;
	}

	public int GetUnclaimedLeagueRewardsCount()
	{
		return 0;
	}

	public bool IsUnclaimedLeagueRewards()
	{
		return false;
	}

	public bool IsLeagueRewardUnclaimed(DataTypes.Leagues league)
	{
		return false;
	}

	private bool IsLeagueRewardUnclaimed(IConfigArenaLeague leagueCfg)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CClaimLeagueReward_003Ed__71))]
	public UniTask<LeagueReward> ClaimLeagueReward(DataTypes.Leagues league, bool isAutoClaim, CancellationToken token)
	{
		return default;
	}

	public void ArenaRefill()
	{
	}

	public IEnumerable<IDataModelMission> GetProgressMissions(DataTypes.Leagues league, bool isProgressLeague)
	{
		return null;
	}

	public bool IsUnclaimedMissionsRewards()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CClaimMissionsRewards_003Ed__75))]
	public UniTask<IReadOnlyList<IDataModelItem>> ClaimMissionsRewards(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CClearNewDefenseLogCount_003Ed__76))]
	public UniTask ClearNewDefenseLogCount(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__77))]
	private UniTask<bool> Init(CancellationToken token)
	{
		return default;
	}

	private DataTypes.Leagues GetProgressLeague(IDataModelMission mission)
	{
		return DataTypes.Leagues.Unknown;
	}

	private void InvokeArenaChanged(IEventBase eventBase)
	{
	}

	private void InvokeArenaSeasonCompleted(IEventBase eventBase)
	{
	}

	private void OnLeagueChanged(DataTypes.Leagues oldLeague)
	{
	}

	private void OnAfterInterstitial()
	{
	}
}
