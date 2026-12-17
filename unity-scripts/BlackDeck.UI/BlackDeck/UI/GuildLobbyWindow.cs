using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildLobbyWindow : BaseWindowWithData<GuildLobbyWindowData>, ITopPanelWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COpenGodsAsync_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildLobbyWindow _003C_003E4__this;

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
	[Space]
	private TopPanel topPanel;

	[Space]
	[SerializeField]
	private DownloadImage isleImage;

	[SerializeField]
	private RectTransform godsPreviewInfoButton;

	[Space]
	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text onlineText;

	[SerializeField]
	private TMP_Text membersText;

	[SerializeField]
	private TMP_Text powerText;

	[SerializeField]
	[Space]
	private MainMenuOffersList offersList;

	[SerializeField]
	private GuildIcon guildIcon;

	[SerializeField]
	private GuildBossPanel guildBossPanel;

	[SerializeField]
	private GuildWarLobbyPanel guildWarLobbyPanel;

	[SerializeField]
	private RectTransform guildWarsRectTransform;

	[SerializeField]
	[Space]
	private Castle castle;

	[SerializeField]
	private GameObject testFightButtonState;

	[Space]
	[SerializeField]
	private ChatMessagePanel guildChatMessagePanel;

	[SerializeField]
	private int nameTextMaxSymbols;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureGuildWar _featureGuildWar;

	private IFeaturePlayer _featurePlayer;

	private IFeatureApplication _featureApplication;

	private IFeatureBattle _featureBattle;

	private IFeatureAlerts _featureAlerts;

	private IFeatureTutorial _featureTutorial;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureOffers _featureOffers;

	private IFeatureGodsDecks _featureGodsDecks;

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

	protected override void AfterClose()
	{
	}

	private void SetupCastle()
	{
	}

	public void OpenGuildChatOnClick()
	{
	}

	public void OnGuildQuestsTap()
	{
	}

	public void OnGuildBossTap()
	{
	}

	public void OnGuildWarsTap()
	{
	}

	public void OnGuildShopTap()
	{
	}

	public void OnGuildWarGodsSummonTap()
	{
	}

	public void OpenGuildInfoOnClick()
	{
	}

	public void OpenGuildFeaturesInfoOnClick()
	{
	}

	public void OpenGodsOnClick()
	{
	}

	public void OnGodsPreviewInfoTap()
	{
	}

	public void OnTestFightTap()
	{
	}

	private IBaseWindow TestFight()
	{
		return null;
	}

	private void OnGuildWarsChanged()
	{
	}

	private bool TriggerOpen()
	{
		return false;
	}

	private void OnRoleChanged(bool isPromoted)
	{
	}

	private bool RoleChanged(bool isPromoted)
	{
		return false;
	}

	private void ShowOffers()
	{
	}

	private void UpdateGuildInfo()
	{
	}

	private void UpdateUsersOnline(int onlineAmount)
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	private void OnJoinLeaveGuild()
	{
	}

	private void CheckGuildDailyQuest()
	{
	}

	private bool CheckGuildLevelUp()
	{
		return false;
	}

	private void OnPlayerIsBannedChanged()
	{
	}

	private void UpdateGuildBoss()
	{
	}

	private void OnGuildBossesStateChanged()
	{
	}

	[AsyncStateMachine(typeof(_003COpenGodsAsync_003Ed__63))]
	private UniTask OpenGodsAsync(CancellationToken token)
	{
		return default;
	}
}
