namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelTraits
{

	public IReadOnlyList<IDataModelTrait> Traits
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelTrait> get_Traits() { }

	public int GetTraitLevel(string cardId) { }

}

