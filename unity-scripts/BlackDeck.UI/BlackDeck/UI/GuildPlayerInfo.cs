using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildPlayerInfo : PoolElement
{
	[SerializeField]
	private PositionIcon positionIcon;

	[SerializeField]
	private UserIcon icon;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text roleText;

	[SerializeField]
	private TMP_Text deckPowerText;

	[SerializeField]
	private TMP_Text arenaCupsText;

	[SerializeField]
	private GameObject highlightState;

	[SerializeField]
	private GuildPlayerOnlineInfo onlineInfo;

	[SerializeField]
	private EffectGradientText nameGoldEffect;

	private IFeatureGuilds _featureGuilds;

	private IFeatureArena _featureArena;

	private NetworkGuildInfo _guildInfo;

	private NetworkUserInfo _playerInfo;

	public override void OnCreate()
	{
	}

	public void Setup(NetworkGuildInfo guildInfo, NetworkUserInfo playerInfo, int index)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}
}
