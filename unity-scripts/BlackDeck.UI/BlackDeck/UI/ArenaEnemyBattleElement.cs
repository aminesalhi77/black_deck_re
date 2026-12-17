using UnityEngine;

namespace BlackDeck.UI;

internal sealed class ArenaEnemyBattleElement : ArenaEnemyElement
{
	[SerializeField]
	private ArenaPlayerInfo playerInfo;

	[SerializeField]
	private GameObject backgroundNormal;

	[SerializeField]
	private GameObject backgroundWin;

	private bool _isWin;

	public IDataModelArenaPlayer Player => null;

	public int UIPosition { get; set; }

	public BigNumber DeckPower => default;

	public override void OnCreate()
	{
	}

	public void Setup(IDataModelArenaPlayer player, bool isWin, NetworkGuildInfo guildInfo)
	{
	}

	public override void Setup(IDataModelArenaPlayer player, NetworkGuildInfo guildInfo, bool isPlayerInfoUpdated = true)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnClick()
	{
	}
}
