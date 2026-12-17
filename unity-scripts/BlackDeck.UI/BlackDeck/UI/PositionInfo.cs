using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class PositionInfo : BaseElement
{
	[SerializeField]
	private Image lockStateImage;

	[SerializeField]
	private GameObject attackState;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	[Space]
	private Image spotImage;

	[SerializeField]
	private Image playerDeckAlertImage;

	[SerializeField]
	private Sprite unitSpotSprite;

	[SerializeField]
	private Sprite godSpotSprite;

	[SerializeField]
	private TMP_Text slotsCountText;

	private string _attackerGuildId;

	private ConfigEnums.GuildWarPosition _warPosition;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

	private IFeatureArena _featureArena;

	private bool _isDestroyed;

	private bool _isAnySlotsForAttack;

	private bool _isAllFilled;

	public bool IsDestroyed => false;

	public bool IsAnySlotsForAttack => false;

	public bool IsAllFilled => false;

	public override void OnCreate()
	{
	}

	public void Setup(string attackerGuildId, ConfigEnums.GuildWarPosition warPosition, IEnumerable<NetworkGuildWarChampion> champions, IEnumerable<NetworkGuildWarAction> actions, bool isLockState)
	{
	}

	private bool CheckChampionPositionSlot(NetworkGuildWarChampion champion, int slot)
	{
		return false;
	}

	private bool IsDestroyedSlot(NetworkGuildWarAction action, NetworkGuildWarChampion champion, int slot, IConfigGuildWarMapLocation locationConfig)
	{
		return false;
	}

	private bool IsFightSlot(NetworkGuildWarAction action, NetworkGuildWarChampion champion, int slot)
	{
		return false;
	}
}
