namespace BlackDeck;

public interface IDataModelSeeds
{
	int GetSeed<T>() where T : IDataRequest;
}
