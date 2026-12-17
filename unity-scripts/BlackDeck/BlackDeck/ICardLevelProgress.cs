namespace BlackDeck;

public interface ICardLevelProgress
{
	int Level { get; }

	int Exp { get; }

	int PrevLevel { get; }

	int PrevExp { get; }

	int AddExp { get; }

	int Damage { get; set; }

	bool IsKilled { get; }

	int PointsFromKill { get; }
}
