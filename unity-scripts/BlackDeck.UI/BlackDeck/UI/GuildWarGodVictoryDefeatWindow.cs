using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarGodVictoryDefeatWindow : VictoryDefeatWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public GuildWarGodVictoryDefeatWindow _003C_003E4__this;

		public CancellationToken token;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnContinueTapAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarGodVictoryDefeatWindow _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass38_0 _003C_003E8__1;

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
	private struct _003CWaitHide_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarGodVictoryDefeatWindow _003C_003E4__this;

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
	private DownloadImage backgroundImage;

	[SerializeField]
	[Header("Controller")]
	private GuildWarPointsBar guildPointsBar;

	[SerializeField]
	private TMP_Text damageText;

	[SerializeField]
	[Header("Enemy")]
	private GameObject enemyVictoryBar;

	[SerializeField]
	private UserIcon enemyUserIcon;

	[SerializeField]
	private TMP_Text enemyNameText;

	[SerializeField]
	private EffectGradientText enemyNameEffect;

	[SerializeField]
	private TMP_Text enemyDeckPowerText;

	[SerializeField]
	private AltarHPProgressPanel altarHpProgressPanel;

	[SerializeField]
	private GuildWarGodVictoryDefeatCardsPanel enemyCardsPanel;

	[SerializeField]
	[Header("Player")]
	private GameObject playerVictoryBar;

	[SerializeField]
	private UserIcon playerUserIcon;

	[SerializeField]
	private TMP_Text playerNameText;

	[SerializeField]
	private EffectGradientText playerNameEffect;

	[SerializeField]
	private TMP_Text playerDeckPowerText;

	[SerializeField]
	private TMP_Text playerPointsText;

	[SerializeField]
	private RectTransform playerPointsPanelRect;

	[SerializeField]
	private GameObject playerPointsPanelState;

	private GuildWarGodVictoryDefeatWindowData _windowData;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGodsDecks _featureGodsDecks;

	private IFeaturePlayer _featurePlayer;

	private IFeatureCardsStats _featureCardsStats;

	private bool _isWarState;

	private const string InfoLocKey = "Info.Guilds.GuildWar.VictoryDefeatWindow.";

	private const string HpTextFormat = "<sprite name=HealthIcon> <color=#ffc1c2>{0}</color>/{1}";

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

	private void SetupEnemy()
	{
	}

	private void SetupPlayer()
	{
	}

	public void OnBattleScoreTap()
	{
	}

	public void OnContinueTapHandler()
	{
	}

	protected override void AnimationStage7()
	{
	}

	private void OnGuildWarsChanged()
	{
	}

	[AsyncStateMachine(typeof(_003COnContinueTapAsync_003Ed__38))]
	private UniTask OnContinueTapAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitHide_003Ed__39))]
	private UniTask WaitHide(CancellationToken token)
	{
		return default;
	}
}
