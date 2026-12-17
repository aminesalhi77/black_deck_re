using UnityEngine;

namespace BlackDeck.UI;

public class ChampionInfoPopUp : PlayerInfoPopUp, IGuildWindow
{
	[SerializeField]
	protected PositionPanel positionPanel;

	[SerializeField]
	protected GameObject attackState;

	[SerializeField]
	protected GameObject defendState;

	[SerializeField]
	private GameObject positionState;

	[SerializeField]
	private RectTransform decksRect;

	[SerializeField]
	private RectTransform decksBlockRect;

	[SerializeField]
	private float decksHeight;

	[SerializeField]
	private float decksPositionHeight;

	[SerializeField]
	private float decksBlockTop;

	[SerializeField]
	private float decksBlockPositionTop;

	public override void Setup(IDataModelArenaPlayer enemyPlayer, NetworkGuildInfo guildInfo, bool attackDeck = false, bool isPlayerInfoUpdated = true, NetworkGuildWarChampion champion = null, int deckIndex = -1, bool forceSelectButtonsState = false, IDataModelArenaLog? log = null)
	{
	}

	protected override void ResetWindow()
	{
	}

	public void UpdateInfo(IDataModelArenaPlayer enemyPlayer, NetworkGuildInfo guildInfo)
	{
	}

	private void OnSelectedDeckChanged(int deckIndex)
	{
	}
}
