namespace BlackDeck;

[NullableContext(1)]
public interface IPackageGenerateLoot
{

	public IReadOnlyList<IDataModelItem> Loot
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> get_Loot() { }

}

