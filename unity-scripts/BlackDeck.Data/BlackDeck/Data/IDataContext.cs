namespace BlackDeck.Data;

public interface IDataContext
{
	string PlayerId { get; }

	long PlayerTimeCreate { get; }

	DataPlayer PlayerData { get; }

	IConfig Config { get; }

	IDataAnalytics Analytics { get; }

	T GetFeature<T>() where T : notnull, IDataFeature;
}
