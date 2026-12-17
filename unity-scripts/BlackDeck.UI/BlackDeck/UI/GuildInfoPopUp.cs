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

public class GuildInfoPopUp : BaseWindowWithData<GuildInfoWindowData>, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CJoinAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public GuildInfoPopUp _003C_003E4__this;

		public CancellationToken token;

		private bool _003CisUseSearchFilters_003E5__2;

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
	private struct _003CLeaveTapAsync_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public GuildInfoPopUp _003C_003E4__this;

		public CancellationToken token;

		private UniTask<NetworkUserInfo>.Awaiter _003C_003Eu__1;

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
	private struct _003CRefreshAsync_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GuildInfoPopUp _003C_003E4__this;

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
	private GuildProgressPanel guildProgressPanel;

	[SerializeField]
	private GuildIcon icon;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private TMP_Text languageText;

	[SerializeField]
	private TMP_Text deckPowerText;

	[SerializeField]
	private TMP_Text countText;

	[SerializeField]
	private TMP_Text joinLockedText;

	[SerializeField]
	private TMP_Text sendRequestLockedText;

	[SerializeField]
	private GameObject joinButtonState;

	[SerializeField]
	private GameObject sendRequestButtonState;

	[SerializeField]
	private GameObject joinLockedButtonState;

	[SerializeField]
	private GameObject sendRequestLockedButtonState;

	[SerializeField]
	private GameObject joinDisabledButtonState;

	[SerializeField]
	private GameObject sendRequestDisabledButtonState;

	[SerializeField]
	private GameObject requestSentButtonState;

	[SerializeField]
	private GameObject rejectedButtonState;

	[SerializeField]
	private GameObject editButtonState;

	[SerializeField]
	private GameObject guildMessageButtonState;

	[SerializeField]
	private GameObject leaveButtonState;

	[SerializeField]
	private GameObject searchButtonState;

	[SerializeField]
	private GameObject joinFullButtonState;

	[SerializeField]
	private EffectScroll playersScroll;

	[SerializeField]
	private Transform playersRoot;

	[SerializeField]
	private RectTransform joinDisabledButtonRect;

	[SerializeField]
	private RectTransform sendRequestDisabledButtonRect;

	[SerializeField]
	private RectTransform requestSentButtonRect;

	[SerializeField]
	private RectTransform rejectedButtonRect;

	[SerializeField]
	private RectTransform guildMessageButtonRect;

	[Space]
	[SerializeField]
	private RectTransform guildShardPanelRect;

	[SerializeField]
	private TMP_Text guildShardText;

	private IFeatureGuilds _featureGuilds;

	private IFeatureArena _featureArena;

	private IFeatureTimer _featureTimer;

	private IFeatureRank _featureRank;

	private readonly GuildInfoUpdater _guildInfoUpdater;

	private readonly List<GuildPlayerInfo> _players;

	private bool _isHaveGuild;

	private bool _isMyGuild;

	private IRankLock _lockRank;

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

	public void SetGuildInfo(NetworkGuildInfo guildInfo)
	{
	}

	public void OnJoinTap()
	{
	}

	public void OnSendRequestTap()
	{
	}

	public void OnJoinLockedTap()
	{
	}

	public void OnSendRequestLockedTap()
	{
	}

	public void OnJoinDisabledTap()
	{
	}

	public void OnSendRequestDisabledTap()
	{
	}

	public void OnRequestSentTap()
	{
	}

	public void OnRejectedTap()
	{
	}

	public void OnEditTap()
	{
	}

	public void OnGuildMessageTap()
	{
	}

	public void OnLeaveTap()
	{
	}

	public void OnSearchTap()
	{
	}

	public void OnJoinFullTap()
	{
	}

	public void OnShardTap()
	{
	}

	[AsyncStateMachine(typeof(_003CLeaveTapAsync_003Ed__60))]
	private UniTaskVoid LeaveTapAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CJoinAsync_003Ed__61))]
	private UniTaskVoid JoinAsync(CancellationToken token)
	{
		return default;
	}

	private void OnGuildChanged()
	{
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__63))]
	private UniTask RefreshAsync(CancellationToken token)
	{
		return default;
	}

	private void OnGuildRemoved(string guildId)
	{
	}

	private void OnGuildLeave()
	{
	}

	private void Refresh()
	{
	}
}
