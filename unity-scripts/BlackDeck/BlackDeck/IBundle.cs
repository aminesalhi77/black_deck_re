namespace BlackDeck;

public interface IBundle
{
	string Name { get; }

	int Size { get; }

	string Hash { get; }

	int AbGroup { get; }
}
