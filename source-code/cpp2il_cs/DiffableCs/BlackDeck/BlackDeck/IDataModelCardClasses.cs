namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelCardClasses
{

	public IReadOnlyList<IDataModelCardClass> CardClasses
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelCardClass> get_CardClasses() { }

	public int GetCardClassLevel(CardClassType classType) { }

}

