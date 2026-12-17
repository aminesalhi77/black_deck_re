namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class CounterWeightsConfig
{
	[FromCsv("Level")]
	[SerializeField]
	private int level; //Field offset: 0x10
	[SerializeField]
	private List<Int32> weights; //Field offset: 0x18

	public int Level
	{
		 get { } //Length: 8
	}

	public List<Int32> Weights
	{
		 get { } //Length: 8
	}

	public CounterWeightsConfig() { }

	public void Add(int weight) { }

	public int get_Level() { }

	public List<Int32> get_Weights() { }

}

