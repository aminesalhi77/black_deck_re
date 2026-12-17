using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarBastionDefensePlayerInfo : GuildWarBastionBasePlayerInfo
{
	[Space]
	[SerializeField]
	private TMP_Text emptyInfoText;

	[Space]
	[SerializeField]
	private GameObject highlightState;

	[Space]
	[SerializeField]
	private TMP_Text pointsText;

	[SerializeField]
	private TMP_Text statusText;

	[SerializeField]
	private Image defeatImage;

	[SerializeField]
	private GameObject inFightState;

	public void SetupNoDefense(string warId)
	{
	}

	public void SetupEmptyCollected(int attackPoints)
	{
	}

	public void SetupUser(IGuildWarBastionInfo bastionInfo, bool isDefenderAlive, bool isInFight)
	{
	}

	public void SetupUser(NetworkGuildWarChampion champion, int deckIndex)
	{
	}

	public void OnButtonTap()
	{
	}

	private void OpenChampionInfoButtonAction()
	{
	}

	private void NoDefenseButtonAction()
	{
	}

	private void EmptyCollectedButtonAction()
	{
	}

	public override void ResetElement()
	{
	}
}
