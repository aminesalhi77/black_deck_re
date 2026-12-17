namespace BlackDeck;

public interface IFragmentSummonLoot
{
	bool IsIncome { get; set; }

	int Count { get; set; }

	int All { get; set; }

	string CardId { get; set; }
}
