namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionPastOffensePlayerInfo : GuildWarBastionBasePlayerInfo
{
	[SerializeField]
	[Space]
	private TMP_Text emptyInfoText; //Field offset: 0xE0
	[SerializeField]
	[Space]
	private TMP_Text skullText; //Field offset: 0xE8
	[SerializeField]
	private TMP_Text pointsText; //Field offset: 0xF0
	[SerializeField]
	private TMP_Text statusText; //Field offset: 0xF8
	[SerializeField]
	private Image winImage; //Field offset: 0x100
	[SerializeField]
	private Image lockImage; //Field offset: 0x108

	public GuildWarBastionPastOffensePlayerInfo() { }

	private void CollectedSlotButtonAction() { }

	private void EmptySlotButtonAction() { }

	public void OnButtonTap() { }

	private void OpenChampionInfoButtonAction() { }

	public virtual void ResetElement() { }

	public void SetupEmpty(string warId, bool isBastionClose) { }

	public void SetupEmptyCollected(int attackPoints) { }

	public void SetupUser(NetworkGuildWarAction action, bool isDefenderAlive, IGuildWarBastionInfo bastionInfo) { }

	public void SetupUser(NetworkGuildWarChampion champion, int deckIndex, bool isBastionClose) { }

	private void SlotCloseButtonAction() { }

}

