namespace BlackDeck;

public interface ITowerCardID
{
	string CardID { get; }

	int Level { get; }

	int CagedLevel { get; }

	void SetLevel(int level);

	void SetCagedLevel(int cagedLevel);
}
