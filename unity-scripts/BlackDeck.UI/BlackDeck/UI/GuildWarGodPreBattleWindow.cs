using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarGodPreBattleWindow : BaseWindowWithData<GuildWarPreBattleWindowData>, IGuildWindow, IGuildWarPreBattleWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartBattle_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarGodPreBattleWindow _003C_003E4__this;

		public CancellationToken token;

		private int _003CdefenderPositionRaw_003E5__2;

		private ConfigEnums.GuildWarPosition _003CdefenderPosition_003E5__3;

		private int _003CdeckIndex_003E5__4;

		private NetworkGuildWarChampion _003CchampionAttacker_003E5__5;

		private NetworkGuildWarChampion _003CchampionDefender_003E5__6;

		private IReadOnlyList<IDeckCard> _003CdefenderCards_003E5__7;

		private BigNumber _003CdefenderDp_003E5__8;

		private NetworkGuildWarAction _003CresultAction_003E5__9;

		private DataRequestGuildWarGodStartBattle _003Crequest_003E5__10;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<NetworkGuildWarAction>.Awaiter _003C_003Eu__2;

		private UniTask<DataRequestGuildWarGodStartBattle>.Awaiter _003C_003Eu__3;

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
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private TMP_Text bastionHeaderText;

	[SerializeField]
	private GuildWarPreBattleEnemyInfo enemyInfo;

	[SerializeField]
	private DecksPreBattlePanel enemyDecks;

	[SerializeField]
	private DecksPreBattlePanel myDecks;

	[SerializeField]
	private TMP_Text attackCostText;

	[SerializeField]
	private SwapStateButton attackButton;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private HintScrollEffect hintScrollEffect;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildWar _featureGuildWar;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureApplication _featureApplication;

	private IFeatureTimer _featureTimer;

	private IFeatureAdInterstitial _featureAdInterstitial;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureDecks _featureDecks;

	private IFeatureAutoEquipDeck _featureAutoEquipDeck;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureGods _featureGods;

	private IFeatureCardsStats _featureCardsStats;

	private string? _currentWarId;

	private UniTask _fightTask;

	private bool _waitAdInterstitial;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnVisible()
	{
	}

	public bool IsMatchingChampion(string championId, int position)
	{
		return false;
	}

	public void UpdateEnemyDeck(NetworkGuildWarChampion championDefender)
	{
	}

	private void OnGuildWarsChangedHandler()
	{
	}

	private void OnAutoEquipDeckHandler(string changedDeckId)
	{
	}

	public void OnAttackTap()
	{
	}

	public void OnOutOfAttemptsTap()
	{
	}

	private void ShowCantEnterPopUp(bool isOutOfAttempts)
	{
	}

	[AsyncStateMachine(typeof(_003CStartBattle_003Ed__38))]
	private UniTask StartBattle(CancellationToken token)
	{
		return default;
	}

	private void OnAfterInterstitial()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void ScrollHint()
	{
	}
}
