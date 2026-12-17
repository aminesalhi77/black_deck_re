namespace BlackDeck.Data;

public class CardLevelProgress : ICardLevelProgress
{
	public int Level { get; set; }

	public int Exp { get; set; }

	public int PrevLevel { get; set; }

	public int PrevExp { get; set; }

	public int AddExp { get; set; }

	public int Damage { get; set; }

	public bool IsKilled { get; set; }

	public int PointsFromKill { get; set; }
}
