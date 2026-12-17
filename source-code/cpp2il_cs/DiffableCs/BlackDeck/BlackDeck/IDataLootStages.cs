namespace BlackDeck;

[NullableContext(1)]
public interface IDataLootStages
{

	public IReadOnlyList<IDataLootStage> Loots
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootStage> get_Loots() { }

}

