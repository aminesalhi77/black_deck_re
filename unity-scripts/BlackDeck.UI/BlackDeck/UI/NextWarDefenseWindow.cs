using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class NextWarDefenseWindow : BaseWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COpenDeckBuilderWindow_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NextWarDefenseWindow _003C_003E4__this;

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

	[Space]
	[SerializeField]
	private GuildIcon guildIcon;

	[SerializeField]
	private TMP_Text onlineText;

	[SerializeField]
	[Space]
	private Castle defenseCastle;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private TMP_Text championCountText;

	[SerializeField]
	private TMP_Text decksCountText;

	[SerializeField]
	private ChampionLabel championLabel;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

	private IFeatureTimer _featureTimer;

	private IFeatureDecks _featureDecks;

	private IFeatureTutorial _featureTutorial;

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

	protected override void AfterClose()
	{
	}

	public void OnInfoButtonTap()
	{
	}

	public void OnManageDecksTap()
	{
	}

	public void OnChampionsTapHandler()
	{
	}

	public void OnGuildTap()
	{
	}

	public void OpenGuildChatOnClick()
	{
	}

	private void UpdateUsersOnline(int onlineAmount)
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	private void UpdateGuildInfo()
	{
	}

	private void TriggerOpen()
	{
	}

	[AsyncStateMachine(typeof(_003COpenDeckBuilderWindow_003Ed__28))]
	private UniTask OpenDeckBuilderWindow(CancellationToken token)
	{
		return default;
	}

	private void UpdateInfo()
	{
	}

	private void OnGuildWarsChanged()
	{
	}

	private void OnDeckChanged(string changedDeckId)
	{
	}

	private void OnTimerUpdated()
	{
	}
}
