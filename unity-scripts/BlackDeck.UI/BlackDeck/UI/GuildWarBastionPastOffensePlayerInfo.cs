using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarBastionPastOffensePlayerInfo : GuildWarBastionBasePlayerInfo
{
	[Space]
	[SerializeField]
	private TMP_Text emptyInfoText;

	[Space]
	[SerializeField]
	private TMP_Text skullText;

	[SerializeField]
	private TMP_Text pointsText;

	[SerializeField]
	private TMP_Text statusText;

	[SerializeField]
	private Image winImage;

	[SerializeField]
	private Image lockImage;

	public void SetupEmpty(string warId, bool isBastionClose)
	{
	}

	public void SetupEmptyCollected(int attackPoints)
	{
	}

	public void SetupUser(NetworkGuildWarAction action, bool isDefenderAlive, IGuildWarBastionInfo bastionInfo)
	{
	}

	public void SetupUser(NetworkGuildWarChampion champion, int deckIndex, bool isBastionClose)
	{
	}

	public void OnButtonTap()
	{
	}

	public override void ResetElement()
	{
	}

	private void EmptySlotButtonAction()
	{
	}

	private void SlotCloseButtonAction()
	{
	}

	private void CollectedSlotButtonAction()
	{
	}

	private void OpenChampionInfoButtonAction()
	{
	}
}
