namespace BlackDeck.UI;

internal sealed class ArenaLeaguePointsMilestone : PoolElement
{
	[Nullable(1)]
	[SerializeField]
	private TMP_Text pointsText; //Field offset: 0x50

	public ArenaLeaguePointsMilestone() { }

	public void Setup(int points) { }

}

