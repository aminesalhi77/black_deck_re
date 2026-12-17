using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarBastionPastDefensePlayerInfo : GuildWarBastionBasePlayerInfo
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

	public void SetupNoDefense(string warId)
	{
	}

	public void SetupCollected(int attackPoints)
	{
	}

	public void SetupUser(NetworkGuildWarAction action, bool isDefenderAlive, IGuildWarBastionInfo bastionInfo)
	{
	}

	public void SetupUser(NetworkGuildWarChampion champion, int deckIndex)
	{
	}

	public void OnButtonTap()
	{
	}

	public override void ResetElement()
	{
	}

	private void NoDefenseButtonAction()
	{
	}

	private void EmptyCollectedButtonAction()
	{
	}

	private void OpenChampionInfoButtonAction()
	{
	}
}
