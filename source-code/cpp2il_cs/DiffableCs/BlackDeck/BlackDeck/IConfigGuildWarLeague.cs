namespace BlackDeck;

public interface IConfigGuildWarLeague
{

	public int DemotionCount
	{
		 get { } //Length: 0
	}

	public int GuildCount
	{
		 get { } //Length: 0
	}

	public GuildWarLeague League
	{
		 get { } //Length: 0
	}

	public int PointsMultiplier
	{
		 get { } //Length: 0
	}

	public int PromotionCount
	{
		 get { } //Length: 0
	}

	public int get_DemotionCount() { }

	public int get_GuildCount() { }

	public GuildWarLeague get_League() { }

	public int get_PointsMultiplier() { }

	public int get_PromotionCount() { }

}

