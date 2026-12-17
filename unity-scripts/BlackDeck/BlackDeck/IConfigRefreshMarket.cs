namespace BlackDeck;

public interface IConfigRefreshMarket
{
	int Cooldown { get; }

	int Price { get; }
}
