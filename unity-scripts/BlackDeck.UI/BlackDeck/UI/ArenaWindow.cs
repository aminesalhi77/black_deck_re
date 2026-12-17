using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class ArenaWindow : BaseWindowWithData<ArenaWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public IBaseWindow popup;

		public ArenaWindow _003C_003E4__this;

		internal bool _003CForceClaimLeagueReward_003Eb__0()
		{
			return false;
		}

		internal bool _003CForceClaimLeagueReward_003Eb__1()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public IBaseWindow popup;

		public ArenaWindow _003C_003E4__this;

		internal bool _003CClaimMissionsRewards_003Eb__0()
		{
			return false;
		}

		internal bool _003CClaimMissionsRewards_003Eb__1()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimLeagueRewardAndMissionsRewards_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ArenaWindow _003C_003E4__this;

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
	private struct _003CClaimMissionsRewards_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArenaWindow _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass22_0 _003C_003E8__1;

		private UniTask<System.Collections.Generic.IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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
	private struct _003CForceClaimLeagueReward_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArenaWindow _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

		private DataTypes.Leagues _003CunclaimedLeagueReward_003E5__2;

		private UniTask<LeagueReward>.Awaiter _003C_003Eu__1;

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

	[Header("Controller")]
	[SerializeField]
	private ArenaPanel[] panels;

	[SerializeField]
	private ArenaPanelPlayerInfo panelInfo;

	[SerializeField]
	private TabsPanel tabs;

	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private TimerBarUI timerRanking;

	private IFeatureArena _featureArena;

	private IFeatureAlerts _featureAlerts;

	private IFeatureTimer _featureTimer;

	private IFeatureMail _featureMail;

	private IFeatureGuilds _featureGuilds;

	private IFeaturePlayer _featurePlayer;

	private IFeatureBattle _featureBattle;

	private bool _isOpen;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnInfoTap()
	{
	}

	[AsyncStateMachine(typeof(_003CForceClaimLeagueReward_003Ed__21))]
	private UniTask ForceClaimLeagueReward(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CClaimMissionsRewards_003Ed__22))]
	private UniTask ClaimMissionsRewards(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CClaimLeagueRewardAndMissionsRewards_003Ed__23))]
	private UniTaskVoid ClaimLeagueRewardAndMissionsRewards(CancellationToken token)
	{
		return default;
	}

	private void CheckClaimMissionsRewards()
	{
	}

	private void TimerUpdatedHandler()
	{
	}

	public void SelectTab(int index)
	{
	}

	public void SelectTabLeague(bool isNextLeague)
	{
	}

	public void OpenShop()
	{
	}

	private void OnTabSelected(TabInfo tabInfo)
	{
	}

	private void OnDayCircleChanged()
	{
	}

	private void OnRefresh(bool updateUI)
	{
	}

	public override void OnVisible()
	{
	}

	protected override void AfterOpen()
	{
	}

	private void EnterToWindow()
	{
	}

	private void OnLeagueInfo()
	{
	}

	protected override void AfterClose()
	{
	}

	private void OnPlayerIsBannedChanged()
	{
	}
}
