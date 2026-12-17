using System;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildPanel : PoolElement, ILoadingScrollView
{
	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject loadingState;

	[SerializeField]
	private CanvasGroup loadingCanvasGroup;

	[SerializeField]
	private GuildIcon icon;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text countText;

	[SerializeField]
	private TMP_Text deckPowerText;

	[SerializeField]
	private GameObject openState;

	[SerializeField]
	private GameObject privateState;

	[SerializeField]
	private GameObject simpleState;

	[SerializeField]
	private GameObject actionPanelState;

	[SerializeField]
	private GameObject expelButtonState;

	[SerializeField]
	private GameObject demoteButtonState;

	[SerializeField]
	private GameObject transferLeadershipButtonState;

	[SerializeField]
	private GameObject promoteButtonState;

	[SerializeField]
	private int nameTextMaxSymbols;

	private IFeatureGuilds _featureGuilds;

	private IFeatureArena _featureArena;

	private NetworkUserInfo _myPlayerInfo;

	private bool? _isLoading;

	private NetworkGuildInfo _guildInfo;

	private IDataModelArenaPlayer _arenaPlayerInfo;

	private NetworkUserInfo _userInfo;

	private bool _isUserActions;

	private bool _isDemote;

	private bool _isPromote;

	private bool _isExpel;

	private bool _isTransferLeadership;

	private Action _onLoadingStart;

	public bool IsLoadingPrev => false;

	public bool IsLoadingNext => false;

	public override void OnCreate()
	{
	}

	public void Setup(NetworkGuildInfo guildInfo, IDataModelArenaPlayer arenaPlayerInfo = null, bool? isLoading = null)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	public void OnDemoteExpelTap()
	{
	}

	public void OnPromoteTransferLeadershipTap()
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	private void RefreshGuild(NetworkGuildInfo guildInfo)
	{
	}

	public void LoadingStart()
	{
	}

	public float GetLoadingHeight()
	{
		return 0f;
	}
}
