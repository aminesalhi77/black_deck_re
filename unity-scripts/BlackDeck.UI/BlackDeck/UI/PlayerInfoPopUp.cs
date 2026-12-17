using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class PlayerInfoPopUp : BaseWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpdateArenaPlayerAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public PlayerInfoPopUp _003C_003E4__this;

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
	private static Action m_OnLeagueInfo;

	[SerializeField]
	protected ArenaPlayerInfo arenaPlayerInfo;

	[SerializeField]
	private GuildPanel guildPanel;

	[SerializeField]
	protected DecksPanel enemyDecks;

	[SerializeField]
	private GameObject guildPanelState;

	[SerializeField]
	private GameObject backedState;

	[SerializeField]
	protected DefaultButton leagueButton;

	[SerializeField]
	private TMP_Text backedText;

	[SerializeField]
	private TMP_Text deckNameText;

	protected IFeatureCardCollection FeatureCardCollection;

	protected bool AttackDeck;

	protected NetworkGuildWarChampion Champion;

	protected int DeckIndex;

	protected bool ForceSelectButtonsState;

	protected readonly ArenaPlayerInfoUpdater EnemyPlayerUpdater;

	protected readonly GuildInfoUpdater GuildInfoUpdater;

	private bool _isPlayerInfoUpdated;

	private IDataModelArenaLog? _log;

	private bool _isUpdateArenaPlayer;

	private UniTask _updateTask;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public static event Action OnLeagueInfo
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

	public override void OnCreate()
	{
	}

	public virtual void Setup(IDataModelArenaPlayer enemyPlayer, NetworkGuildInfo guildInfo, bool attackDeck = false, bool isPlayerInfoUpdated = true, NetworkGuildWarChampion champion = null, int deckIndex = -1, bool forceSelectButtonsState = false, IDataModelArenaLog? log = null)
	{
	}

	protected override void ResetWindow()
	{
	}

	protected void UpdateArenaPlayer()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateArenaPlayerAsync_003Ed__28))]
	private UniTask UpdateArenaPlayerAsync(CancellationToken token)
	{
		return default;
	}

	protected void UpdateGuild()
	{
	}

	protected void CardPreBattleTap(CardUI card)
	{
	}

	public void OnLeagueInfoTap()
	{
	}

	private void Update()
	{
	}
}
