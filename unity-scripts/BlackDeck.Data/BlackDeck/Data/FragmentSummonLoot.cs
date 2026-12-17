namespace BlackDeck.Data;

public class FragmentSummonLoot : IFragmentSummonLoot
{
	public bool IsIncome { get; set; }

	public int Count { get; set; }

	public int All { get; set; }

	public string CardId { get; set; }
}
