using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureGuildWar : FeatureBase, IFeatureGuildWar, IFeature
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass112_0
	{
		public DateTime utcTime;

		public TimeSpan rewardTime;

		public FeatureGuildWar _003C_003E4__this;

		internal bool _003CHandleDailyRewards_003Eb__0(NetworkGuildWarInfo wi)
		{
			return false;
		}

		internal bool _003CHandleDailyRewards_003Eb__1(NetworkGuildWarInfo warInfo)
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCheckDailyReward_003Ed__95 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public CancellationToken token;

		private DataRequestGuildWarClaimDailyRewards _003Crequest_003E5__2;

		private UniTask<DataRequestGuildWarClaimDailyRewards>.Awaiter _003C_003Eu__1;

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
	private struct _003CCheckWeeklyReward_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public bool isAddRewards;

		private IDataModelGuildWarSeasonReward _003Creward_003E5__2;

		private NetworkGuildWarMetadataLeaderboard _003Cleaderboard_003E5__3;

		private DataRequestGuildWarClaimWeeklyRewards _003Crequest_003E5__4;

		private UniTask<DataRequestGuildWarClaimWeeklyRewards>.Awaiter _003C_003Eu__1;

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
	private struct _003CClaimWeeklyReward_003Ed__97 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public NetworkGuildWarMetadataLeaderboard leaderboard;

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
	private struct _003CFillDecks_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IEnumerable<NetworkGuildWarChampion> champions;

		public bool attackDeck;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultDecksGet>>.Awaiter _003C_003Eu__1;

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
	private struct _003CFillDecks_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IEnumerable<NetworkGuildWarChampion> championsAttack;

		public IEnumerable<NetworkGuildWarChampion> championsDefend;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultDecksGet>>.Awaiter _003C_003Eu__1;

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
	private struct _003CFillDecks_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<IGuildWarBastionInfo> bastionInfos;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultDecksGet>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGetGuildLeaderboard_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<NetworkGuildWarLeaderboard>> _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public int week;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultGetGuildLeaderboard>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildWarBattleBegan_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NetworkGuildWarAction> _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public string userIdAttacker;

		public string userIdDefender;

		public string userDeckIdAttacker;

		public string userDeckIdDefender;

		public int userDpAttacker;

		public int userDpDefender;

		public int position;

		public int battleStartDpDefender;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildWarBattleComplete_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NetworkRequestBase2<NetworkResultGuildWarBattleResult>> _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public NetworkGuildWarAction guildWarAction;

		public string defenderDeckId;

		public List<string> defenderKilledCards;

		public int cardsCount;

		public int pointsAll;

		public CancellationToken token;

		private NetworkRequestBase2<NetworkResultGuildWarBattleResult> _003CrequestGuildWarBattleComplete_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGuildWarBattleEmpty_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<NetworkGuildWarAction>> _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public string wardId;

		public CancellationToken token;

		private List<NetworkGuildWarAction> _003CsendActions_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleEmptyResult>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildWarGodBattleBegan_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NetworkGuildWarAction> _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public string userIdAttacker;

		public string userIdDefender;

		public string userDeckIdAttacker;

		public string userDeckIdDefender;

		public int userDpAttacker;

		public int userDpDefender;

		public int position;

		public int battleStartDpDefender;

		public int userAltarHpDefender;

		public int battleStartAltarHpDefender;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildWarGodBattleComplete_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>> _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public NetworkGuildWarAction guildWarAction;

		public string defendDeckId;

		public int pointsAll;

		public int altarDamageReceived;

		public CancellationToken token;

		private NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> _003CrequestGuildWarBattleComplete_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGuildWarsStateChangedAsync_003Ed__110 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public NetworkGuildWarInfo currentWar;

		public CancellationToken token;

		private UniTask<DataRequestGuildWarChanged>.Awaiter _003C_003Eu__1;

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
	private struct _003CHandleDailyRewards_003Ed__112 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass112_0 _003C_003E8__1;

		private UniTask<DataRequestGuildWarUpdateDailyRewards>.Awaiter _003C_003Eu__1;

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
	private struct _003CHandleWeeklyRewards_003Ed__113 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public CancellationToken token;

		private UniTask<DataRequestGuildWarUpdateWeeklyRewards>.Awaiter _003C_003Eu__1;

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
	private struct _003COnGuildWarsChangedAsync_003Ed__111 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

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
	private struct _003COpenChampionsPopUpAsync_003Ed__115 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public string warId;

		public string guildId;

		public bool isPlanningState;

		public CancellationToken token;

		private bool _003CroleAction_003E5__2;

		private bool _003CisWar_003E5__3;

		private (int myGuildScore, int enemyGuildScore) _003Cscore_003E5__4;

		private List<NetworkGuildWarChampion> _003Cchampions_003E5__5;

		private NetworkGuildInfo _003CguildInfo_003E5__6;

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
	private struct _003COpenGuildWarTopWarriorsPopUpAsync_003Ed__116 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public string warId;

		public CancellationToken token;

		private bool _003CisCurrentWar_003E5__2;

		private IEnumerable<NetworkGuildWarChampion> _003CchampionsAttack_003E5__3;

		private IEnumerable<NetworkGuildWarChampion> _003CchampionsDefend_003E5__4;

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
	private struct _003CSelectDeck_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public ConfigEnums.GuildWarPosition warPosition;

		public int slot;

		public int deckIndex;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private struct _003CUpdateChampions_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuildWar _003C_003E4__this;

		public List<string> userIds;

		public bool autoChampions;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private Action m_OnDailyRewardsChanged;

	private IFeatureGuilds _featureGuilds;

	private IFeatureTimer _featureTimer;

	private IFeatureDecks _featureDecks;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureAlerts _featureAlerts;

	private IFeatureGodsDecks _featureGodsDecks;

	private ILocalization _localization;

	private DataFeatureGuildWar _dataFeatureGuildWar;

	private DataFeatureCardsStats _dataFeatureCardsStats;

	private INetworkBackendGuildsApi _backendGuildsApi;

	private readonly Dictionary<string, (IEnumerable<NetworkGuildWarChampion> championsAttack, IEnumerable<NetworkGuildWarChampion> championsDefend)> _championsCache;

	public NetworkGuildWarAction CurrentBattleWarAction { get; set; }

	public NetworkGuildWarChampion DefenderChampion { get; set; }

	public List<IDataModelCard> TestFightCards { get; set; }

	public event Action OnDailyRewardsChanged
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

	public string GetLeagueName(ConfigEnums.GuildWarLeague league)
	{
		return null;
	}

	public string GetCastlePositionName(ConfigEnums.GuildWarPosition bastion)
	{
		return null;
	}

	public bool IsAvailableGuildWars()
	{
		return false;
	}

	public bool IsGuildWarsOld()
	{
		return false;
	}

	public int GetAllPointsFromSlot(string warId)
	{
		return 0;
	}

	public int GetCapturePointsFromBastion(string warId, ConfigEnums.GuildWarPosition position)
	{
		return 0;
	}

	private float GetPointsFactor(string warId)
	{
		return 0f;
	}

	[AsyncStateMachine(typeof(_003CGuildWarBattleBegan_003Ed__35))]
	public UniTask<NetworkGuildWarAction> GuildWarBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildWarGodBattleBegan_003Ed__36))]
	public UniTask<NetworkGuildWarAction> GuildWarGodBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildWarBattleEmpty_003Ed__37))]
	public UniTask<IReadOnlyList<NetworkGuildWarAction>> GuildWarBattleEmpty(string wardId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildWarBattleComplete_003Ed__38))]
	public UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>> GuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<string> defenderKilledCards, int cardsCount, int pointsAll, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildWarGodBattleComplete_003Ed__39))]
	public UniTask<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>> GuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defendDeckId, int pointsAll, int altarDamageReceived, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGetGuildLeaderboard_003Ed__40))]
	public UniTask<IReadOnlyList<NetworkGuildWarLeaderboard>> GetGuildLeaderboard(int week, CancellationToken token)
	{
		return default;
	}

	public NetworkGuildWarInfo GetGuildWarInfo(string warId)
	{
		return null;
	}

	public string GetWarEndTimeString(string warId)
	{
		return null;
	}

	public string GetNextWarStartTimeString()
	{
		return null;
	}

	public string GetPreviousWeekDateString()
	{
		return null;
	}

	public DateTime GetNextWarStartTime()
	{
		return default;
	}

	public IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId)
	{
		return null;
	}

	private IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId, NetworkGuildWars guildWars)
	{
		return null;
	}

	private (int, int) GetGuildWarScore(string warId, string guildId, NetworkGuildWars guildWars)
	{
		return default;
	}

	public (int, int) GetGuildWarScore(string warId)
	{
		return default;
	}

	public int GetGuildWarBastionScore(string warId, ConfigEnums.GuildWarPosition bastion, bool isOffense)
	{
		return 0;
	}

	private Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopAttackers(string warId, string guildId, NetworkGuildWars guildWars)
	{
		return null;
	}

	public Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopAttackers(string warId)
	{
		return null;
	}

	private Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopDefenders(string warId, string guildId, NetworkGuildWars guildWars)
	{
		return null;
	}

	public Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopDefenders(string warId)
	{
		return null;
	}

	public (BigNumber, int) CalculateUserDecksPower(NetworkUserInfo userInfo)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUpdateChampions_003Ed__56))]
	public UniTask UpdateChampions(List<string> userIds, bool autoChampions, CancellationToken token)
	{
		return default;
	}

	private bool IsCurrentWar(NetworkGuildWarInfo warInfo, bool isCheckEmptyWar = true)
	{
		return false;
	}

	public bool IsCurrentWar(string warId)
	{
		return false;
	}

	public string GetGuildWarLogPopUpTitle(NetworkGuildWarInfo warInfo)
	{
		return null;
	}

	public string GetGuildWarStartDateString(NetworkGuildWarInfo warInfo)
	{
		return null;
	}

	public NetworkGuildInfo GetEnemyGuildInfo(string guildId)
	{
		return null;
	}

	public NetworkGuildInfo GetEnemyGuildInfoAtUserId(string userId)
	{
		return null;
	}

	public IReadOnlyList<GuildWarDay> GetCurrentWeek()
	{
		return null;
	}

	public IReadOnlyList<GuildWarDay> GetPreviousWeek()
	{
		return null;
	}

	public NetworkGuildWarInfo? GetCurrentWar(bool isCheckEmptyWar = true)
	{
		return null;
	}

	public NetworkGuildWarInfo? GetWar(DateTime timeUtc)
	{
		return null;
	}

	public bool IsInWar()
	{
		return false;
	}

	private IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId, NetworkGuildWars? guildWars)
	{
		return null;
	}

	public IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId)
	{
		return null;
	}

	public IEnumerable<NetworkGuildWarChampion> GetAllChampions(string warId, string guildId)
	{
		return null;
	}

	public IEnumerable<NetworkGuildWarChampion> GetPlanedActiveChampions()
	{
		return null;
	}

	public IEnumerable<NetworkGuildWarChampion> GetPlanedAllChampions()
	{
		return null;
	}

	public NetworkGuildWarChampion? GetPlanedSelfChampion()
	{
		return null;
	}

	public NetworkGuildWarChampion GetSelfChampion(string warId)
	{
		return null;
	}

	public NetworkGuildWarChampion? GetCurrentSelfChampion()
	{
		return null;
	}

	public void OpenGuildWarInfoPopUp(ConfigEnums.GuildWarLeague league = ConfigEnums.GuildWarLeague.None, bool showRules = false)
	{
	}

	public void OpenGuildWarLogPopUp(string warId)
	{
	}

	public void OpenGuildWarTopWarriorsPopUp(string warId)
	{
	}

	public void OpenChampionsPopUp(string warId, string guildId, bool isPlanningState)
	{
	}

	public bool IsLockMapLocation(ConfigEnums.GuildWarPosition warPosition, IEnumerable<NetworkGuildWarAction> actions)
	{
		return false;
	}

	public bool IsCaptureBastionBattleEmpty(string warId, int position)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CFillDecks_003Ed__82))]
	public UniTask FillDecks(IReadOnlyList<IGuildWarBastionInfo> bastionInfos, CancellationToken token)
	{
		return default;
	}

	public int ConvertPosition(ConfigEnums.GuildWarPosition warPosition, int deckIndex)
	{
		return 0;
	}

	public (ConfigEnums.GuildWarPosition, int) ConvertPosition(int position)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSelectDeck_003Ed__85))]
	public UniTask<bool> SelectDeck(ConfigEnums.GuildWarPosition warPosition, int deckIndex, int slot, CancellationToken token)
	{
		return default;
	}

	public bool IsCurrentWarChampion(string userId)
	{
		return false;
	}

	public IReadOnlyList<IGuildWarBastionInfo> GetBastionInfos(string warId, IConfigGuildWarMapLocation locationConfig, bool isDefense, IReadOnlyList<IGuildWarBastionInfo> lastData)
	{
		return null;
	}

	public NetworkGuildWarChampion GetChampion(string warId, string userId)
	{
		return null;
	}

	private NetworkGuildWarChampion GetChampion(string warId, string userId, NetworkGuildWars guildWars)
	{
		return null;
	}

	public IReadOnlyList<IGuildWarBastionInfo> GetBastionInfosNextWar(IConfigGuildWarMapLocation locationConfig, IReadOnlyList<IGuildWarBastionInfo> lastData)
	{
		return null;
	}

	public bool IsInFightAction(NetworkGuildWarAction action)
	{
		return false;
	}

	public void SetDisableNewWarAlert()
	{
	}

	public int GetGuildWarsRewardsAlert()
	{
		return 0;
	}

	public bool IsDailyReward(string warId)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CCheckDailyReward_003Ed__95))]
	public UniTask CheckDailyReward(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCheckWeeklyReward_003Ed__96))]
	public UniTask<bool> CheckWeeklyReward(bool isAddRewards)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CClaimWeeklyReward_003Ed__97))]
	public UniTask ClaimWeeklyReward(NetworkGuildWarMetadataLeaderboard leaderboard, IReadOnlyList<IDataModelItem> loot)
	{
		return default;
	}

	public (int, int) CalculateDeckPower(NetworkUserInfo userInfo, bool isGodSlot)
	{
		return default;
	}

	public (int, int) CalculateAltarHealth(NetworkUserInfo userInfo)
	{
		return default;
	}

	public string GetGuildWarDayOfWeekString(string dayOfWeek)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CFillDecks_003Ed__101))]
	public UniTask FillDecks(IEnumerable<NetworkGuildWarChampion> champions, bool attackDeck, CancellationToken token)
	{
		return default;
	}

	public bool IsDefenderDead(NetworkGuildWarAction action)
	{
		return false;
	}

	private bool IsCaptureBastionBattleEmpty(IConfigGuildWarMapLocation locationConfig, string warId, int emptySlots)
	{
		return false;
	}

	private int CalculateWarCompleteActions(string warId, IConfigGuildWarMapLocation locationConfig)
	{
		return 0;
	}

	private IReadOnlyList<GuildWarDay> GetWeek(DateTime monday)
	{
		return null;
	}

	private bool IsSupportGuilds()
	{
		return false;
	}

	private void OnGuildLeave()
	{
	}

	private void ClearCache()
	{
	}

	private void OnTimerUpdated()
	{
	}

	[AsyncStateMachine(typeof(_003CGuildWarsStateChangedAsync_003Ed__110))]
	private UniTask GuildWarsStateChangedAsync(NetworkGuildWarInfo? currentWar, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnGuildWarsChangedAsync_003Ed__111))]
	private UniTask OnGuildWarsChangedAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CHandleDailyRewards_003Ed__112))]
	private UniTask HandleDailyRewards(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CHandleWeeklyRewards_003Ed__113))]
	private UniTask HandleWeeklyRewards(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CFillDecks_003Ed__114))]
	private UniTask FillDecks(IEnumerable<NetworkGuildWarChampion> championsAttack, IEnumerable<NetworkGuildWarChampion> championsDefend, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COpenChampionsPopUpAsync_003Ed__115))]
	private UniTask OpenChampionsPopUpAsync(string warId, string guildId, bool isPlanningState, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COpenGuildWarTopWarriorsPopUpAsync_003Ed__116))]
	private UniTask OpenGuildWarTopWarriorsPopUpAsync(string warId, CancellationToken token)
	{
		return default;
	}

	public bool IsAlreadyAttacked(IDeckCard deckCard)
	{
		return false;
	}

	public bool IsAlreadyAttacked(int deckIndex, ConfigEnums.DeckType deckType)
	{
		return false;
	}

	public bool CheckEnergy()
	{
		return false;
	}

	public bool CheckAlreadyAttacked()
	{
		return false;
	}

	public int GetFilledDecksCount()
	{
		return 0;
	}

	public DateTime GetTime()
	{
		return default;
	}

	public DateTime GetCurrentMonday(DateTime currentDate)
	{
		return default;
	}

	private void OnGuildWarDailyRewardsChanged()
	{
	}

	private bool CheckVersion()
	{
		return false;
	}

	private long GetNextWarStartTimeTicks()
	{
		return 0L;
	}
}
