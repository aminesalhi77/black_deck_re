using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarLeaderboardWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpdateLeaderboardAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarLeaderboardWindow _003C_003E4__this;

		public bool isCurrentWeek;

		public CancellationToken token;

		private NetworkGuildWarMetadataLeaderboard _003CguildLeague_003E5__2;

		private UniTask<IReadOnlyList<NetworkGuildWarLeaderboard>>.Awaiter _003C_003Eu__1;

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
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage backgroundImage;

	[Space]
	[SerializeField]
	private GuildIcon guildTopIcon;

	[SerializeField]
	private TMP_Text onlineText;

	[Space]
	[SerializeField]
	private SwapStateButton lastWeekButton;

	[SerializeField]
	private SwapStateButton currentWeekButton;

	[SerializeField]
	[Space]
	private ScrollRect scrollLastWeek;

	[SerializeField]
	private ScrollRect scrollCurrentWeek;

	[Space]
	[SerializeField]
	private TMP_Text guildPositionText;

	[SerializeField]
	private TMP_Text guildShardText;

	[Space]
	[SerializeField]
	private GuildIcon guildBottomIcon;

	[SerializeField]
	private TMP_Text guildNameText;

	[SerializeField]
	private TMP_Text guildPowerText;

	[SerializeField]
	[Space]
	private DownloadImage guildLeagueImage;

	[SerializeField]
	private TMP_Text guildScoreText;

	[Space]
	[SerializeField]
	private RectTransform guildScorePanelRect;

	[SerializeField]
	private RectTransform guildPowerPanelRect;

	[SerializeField]
	private RectTransform guildShardPanelRect;

	[SerializeField]
	private int nameTextMaxSymbols;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

	private readonly List<GuildWarLeaderboardPanel> _lastWeekPanels;

	private readonly List<GuildWarLeaderboardPanel> _currentWeekPanels;

	private readonly string InfoLocKey;

	private readonly string WindowsLocKey;

	private readonly string _positionFormat;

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

	public void OnGuildTap()
	{
	}

	public void OnInfoButtonTap()
	{
	}

	public void OnLeagueTap()
	{
	}

	public void OnDeckpowerPanelClick()
	{
	}

	public void OnScorePanelClick()
	{
	}

	public void OnShardTap()
	{
	}

	public void OnLastWeekTap()
	{
	}

	public void OnCurrentWeekTap()
	{
	}

	private void RefreshLeagueInfo(NetworkGuildWarMetadataLeaderboard guildLeague)
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateLeaderboardAsync_003Ed__42))]
	private UniTask UpdateLeaderboardAsync(bool isCurrentWeek, CancellationToken token)
	{
		return default;
	}

	private void RefreshTabState(bool isCurrentWeek)
	{
	}

	private void ShowLastWeekInfoPopUp()
	{
	}

	private void UpdateGuildInfo()
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	private void UpdateUsersOnline(int onlineAmount)
	{
	}

	private void SetupPanels(IReadOnlyList<NetworkGuildWarLeaderboard> leaderboard, List<GuildWarLeaderboardPanel> panels, ScrollRect scrollRect, bool isCurrentWeek)
	{
	}
}
