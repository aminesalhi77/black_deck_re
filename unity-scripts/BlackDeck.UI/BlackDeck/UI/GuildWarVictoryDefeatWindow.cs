using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarVictoryDefeatWindow : VictoryDefeatWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public GuildWarVictoryDefeatWindow _003C_003E4__this;

		public CancellationToken token;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnContinueTapAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarVictoryDefeatWindow _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass29_0 _003C_003E8__1;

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
	private struct _003CWaitHide_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarVictoryDefeatWindow _003C_003E4__this;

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

	[Header("Controller")]
	[SerializeField]
	private GuildWarPointsBar guildPointsBar;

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
	private GuildWarVictoryDefeatCardsPanel enemyCardsPanel;

	[Header("Player")]
	[SerializeField]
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

	private GuildWarVictoryDefeatWindowData _windowData;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

	private IFeatureDecks _featureDecks;

	private readonly string InfoLocKey;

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

	[AsyncStateMachine(typeof(_003COnContinueTapAsync_003Ed__29))]
	private UniTask OnContinueTapAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitHide_003Ed__30))]
	private UniTask WaitHide(CancellationToken token)
	{
		return default;
	}
}
