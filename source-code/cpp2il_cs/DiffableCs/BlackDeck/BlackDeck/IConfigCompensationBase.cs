namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCompensationBase
{

	public IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 0
	}

	public float Ltv
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> get_Loot() { }

	public float get_Ltv() { }

}

