using UnityEngine;

namespace BlackDeck.UI;

internal sealed class ArenaEnemyPreBattleElement : ArenaEnemyElement
{
	[SerializeField]
	private ArenaPlayerInfo playerInfo;

	private IFeatureArena _featureArena;

	public override void OnCreate()
	{
	}

	public override void Setup(IDataModelArenaPlayer player, NetworkGuildInfo guildInfo, bool isPlayerInfoUpdated = true)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}
}
