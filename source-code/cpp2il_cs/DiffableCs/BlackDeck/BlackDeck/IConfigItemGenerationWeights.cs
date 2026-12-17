namespace BlackDeck;

[NullableContext(1)]
public interface IConfigItemGenerationWeights
{

	public IReadOnlyList<IConfigItemGenerationWeight> ItemGenerationWeight
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigItemGenerationWeight> Get(string id, WeightItemType type) { }

	public IReadOnlyList<IConfigItemGenerationWeight> get_ItemGenerationWeight() { }

}

