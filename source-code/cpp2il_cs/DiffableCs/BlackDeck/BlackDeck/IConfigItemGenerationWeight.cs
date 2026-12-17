namespace BlackDeck;

[NullableContext(1)]
public interface IConfigItemGenerationWeight
{

	public string Filter
	{
		 get { } //Length: 0
	}

	public WeightFilterType FilterType
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public WeightItemType Type
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IWeight> Weights
	{
		 get { } //Length: 0
	}

	public string get_Filter() { }

	public WeightFilterType get_FilterType() { }

	public string get_Id() { }

	public WeightItemType get_Type() { }

	public IReadOnlyList<IWeight> get_Weights() { }

	public string GetRandomValue(List<String> ignoreValue, IGameRandom random) { }

}

