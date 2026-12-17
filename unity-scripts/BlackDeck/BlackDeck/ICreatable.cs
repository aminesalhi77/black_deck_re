namespace BlackDeck;

public interface ICreatable
{
	bool IsCreate { get; }

	void OnCreate();
}
