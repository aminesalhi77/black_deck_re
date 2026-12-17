namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionDefensePlayerInfo : GuildWarBastionBasePlayerInfo
{
	[SerializeField]
	[Space]
	private TMP_Text emptyInfoText; //Field offset: 0xE0
	[SerializeField]
	[Space]
	private GameObject highlightState; //Field offset: 0xE8
	[SerializeField]
	[Space]
	private TMP_Text pointsText; //Field offset: 0xF0
	[SerializeField]
	private TMP_Text statusText; //Field offset: 0xF8
	[SerializeField]
	private Image defeatImage; //Field offset: 0x100
	[SerializeField]
	private GameObject inFightState; //Field offset: 0x108

	public GuildWarBastionDefensePlayerInfo() { }

	private void EmptyCollectedButtonAction() { }

	private void NoDefenseButtonAction() { }

	public void OnButtonTap() { }

	private void OpenChampionInfoButtonAction() { }

	public virtual void ResetElement() { }

	public void SetupEmptyCollected(int attackPoints) { }

	public void SetupNoDefense(string warId) { }

	public void SetupUser(IGuildWarBastionInfo bastionInfo, bool isDefenderAlive, bool isInFight) { }

	public void SetupUser(NetworkGuildWarChampion champion, int deckIndex) { }

}

