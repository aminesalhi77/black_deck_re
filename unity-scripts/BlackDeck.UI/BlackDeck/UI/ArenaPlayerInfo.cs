using System;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

[Serializable]
public class ArenaPlayerInfo : BaseElement
{
	[SerializeField]
	private ArenaPlayerInfoMode mode;

	[SerializeField]
	private GameObject partPosition;

	[SerializeField]
	private GameObject partLog;

	[SerializeField]
	private GameObject partLeague;

	[SerializeField]
	private GameObject partDeltaCups;

	[SerializeField]
	private GameObject partCups;

	[SerializeField]
	private GameObject partPower;

	[SerializeField]
	private GameObject partGuild;

	[SerializeField]
	private GameObject partResult;

	[SerializeField]
	private GameObject partRank;

	[SerializeField]
	private GameObject onlineTextState;

	[SerializeField]
	private TMP_Text playerName;

	[SerializeField]
	private EffectGradientText playerNameGoldenEffect;

	[SerializeField]
	private TMP_Text onlineText;

	[SerializeField]
	private TMP_Text playerRank;

	[SerializeField]
	private TMP_Text[] playerCountCups;

	[SerializeField]
	private TMP_Text[] playerCountPower;

	[SerializeField]
	private DownloadImage playerIcon;

	[SerializeField]
	private ArenaLeagueIcon playerLeagueInfo;

	[SerializeField]
	private TMP_Text playerResult;

	[SerializeField]
	private TMP_Text deltaCupsText;

	[SerializeField]
	private PositionIcon playerPosition;

	[SerializeField]
	private GuildIconName guildIconName;

	[SerializeField]
	private GameObject[] playerResultGo;

	private bool _isInitMode;

	private bool _isNotNullGuildIconName;

	private readonly GuildInfoUpdater _guildInfoUpdater;

	private bool HasRank => false;

	private bool HasResult => false;

	private bool HasPower => false;

	private bool HasGuild => false;

	private bool HasLeague => false;

	private bool HasCups => false;

	private bool HasLog => false;

	private bool HasBattle => false;

	private bool HasPosition => false;

	public BigNumber DeckPower { get; private set; }

	public override void OnCreate()
	{
	}

	public void Setup(ArenaPlayerInfoMode newMode, IDataModelArenaPlayer player, NetworkGuildInfo guildInfo, int result, bool attack, int position = 0, bool isPlayer = false, bool isShowOnlineStatus = false)
	{
	}

	public override void ResetElement()
	{
	}

	private void UpdateGuild()
	{
	}

	private void SetMode(ArenaPlayerInfoMode newMode)
	{
	}

	private string GetOnlineStatus(IDataModelArenaPlayer player)
	{
		return null;
	}
}
