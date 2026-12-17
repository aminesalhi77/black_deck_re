using UnityEngine;

namespace BlackDeck.UI;

public sealed class ArenaEnemyLeaderElement : ArenaEnemyElement
{
	[SerializeField]
	private ArenaPlayerInfo playerInfo;

	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject highlightState;

	private bool _isPlayer;

	private int _position;

	public override void OnCreate()
	{
	}

	public void Setup(IDataModelArenaPlayer enemyProfile, int position, bool isPlayer, NetworkGuildInfo guildInfo)
	{
	}

	public override void Setup(IDataModelArenaPlayer enemyProfile, NetworkGuildInfo guildInfo, bool isPlayerInfoUpdated = true)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnClick()
	{
	}
}
