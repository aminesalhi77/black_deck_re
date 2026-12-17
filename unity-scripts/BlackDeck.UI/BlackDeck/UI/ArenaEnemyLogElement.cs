using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

internal sealed class ArenaEnemyLogElement : ArenaEnemyElement
{
	[SerializeField]
	private ArenaPlayerInfo playerInfo;

	[SerializeField]
	[Space]
	private TMP_Text timeAgoText;

	private bool _isAttack;

	private IDataModelArenaLog _attackLog;

	private IFeatureTimer _featureTimer;

	public override void OnCreate()
	{
	}

	public void Setup(IDataModelArenaLog attackLog, bool isAttack)
	{
	}

	public override void Setup(IDataModelArenaPlayer enemyProfile, NetworkGuildInfo guildInfo, bool isPlayerInfoUpdated = true)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}
}
