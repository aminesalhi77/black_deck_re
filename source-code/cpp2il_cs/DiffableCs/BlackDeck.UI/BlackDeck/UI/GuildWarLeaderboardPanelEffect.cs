namespace BlackDeck.UI;

public class GuildWarLeaderboardPanelEffect
{
	[SerializeField]
	private GuildWarLeague league; //Field offset: 0x10
	[SerializeField]
	private Color color; //Field offset: 0x14

	public Color Color
	{
		 get { } //Length: 12
	}

	public GuildWarLeague League
	{
		 get { } //Length: 8
	}

	public GuildWarLeaderboardPanelEffect() { }

	public Color get_Color() { }

	public GuildWarLeague get_League() { }

}

