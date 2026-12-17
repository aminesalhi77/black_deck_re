namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGodsSummon
{

	public IReadOnlyList<IConfigGodsSummonDropType> DropTypes
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGodsSummonItem> ExistItems
	{
		 get { } //Length: 0
	}

	public IConfigGodsSummonMain Main
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGodsSummonItem> NotExistItems
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGodsSummonDropType> get_DropTypes() { }

	public IReadOnlyList<IConfigGodsSummonItem> get_ExistItems() { }

	public IConfigGodsSummonMain get_Main() { }

	public IReadOnlyList<IConfigGodsSummonItem> get_NotExistItems() { }

	public int GetRandomAmountFromItem(IConfigGodsSummonItem item, IGameRandom gameRandom) { }

	public IConfigGodsSummonItem GetRandomItem(IReadOnlyList<IConfigGodsSummonItem> items, IReadOnlyList<String> topPowerIds, IGameRandom gameRandom) { }

	public IReadOnlyList<ValueTuple`2<Int32, Single>> GetWeightsRate(IReadOnlyList<IConfigGodsSummonWeight> weights) { }

}

