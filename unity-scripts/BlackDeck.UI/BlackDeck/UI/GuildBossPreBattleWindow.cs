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

public class GuildBossPreBattleWindow : BaseWindowWithData<GuildBossDifficultyWindowData>, ITopPanelWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartBattle_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildBossPreBattleWindow _003C_003E4__this;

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

	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text costText;

	[SerializeField]
	private SwapStateButton fightButton;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private TimerBarUI disabledTimerBar;

	[SerializeField]
	private GuildBossDifficulty guildBossDifficulty;

	[SerializeField]
	private GuildBossInfo guildBossInfo;

	[SerializeField]
	private DecksPreBattlePanel decksPanel;

	[SerializeField]
	private Transform cardsRoot;

	[SerializeField]
	private HintScrollEffect hintScrollEffect;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureCardCollection _featureCardCollection;

	private IFeaturePreBattleWindows _featurePreBattleWindow;

	private IFeatureAdInterstitial _featureAdInterstitial;

	private IFeatureTimer _featureTimer;

	private IFeatureDecks _featureDecks;

	private IFeatureAutoEquipDeck _featureAutoEquipDeck;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureCardInfo _featureCardInfo;

	private IConfigGuildBoss _bossConfig;

	private IConfigGuildBossDifficulty _bossDifficultyConfig;

	private readonly List<StageInfoCardUI> _cards;

	private bool _waitAdInterstitial;

	private UniTask _fightTask;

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

	public override void OnVisible()
	{
	}

	private void OnAutoEquipDeckHandler(string changedDeckId)
	{
	}

	public void OnFightTap()
	{
	}

	public void OnOutOfEnergyTap()
	{
	}

	private void ShowCantEnterPopUp()
	{
	}

	private void UpdateInfo()
	{
	}

	[AsyncStateMachine(typeof(_003CStartBattle_003Ed__40))]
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

	private void OnGuildBossesChanged()
	{
	}

	private void OnGuildBossesStateChanged()
	{
	}

	private void ScrollHint()
	{
	}
}
