namespace BlackDeck.Data;

[NullableContext(1)]
public interface IDataContext
{

	public IDataAnalytics Analytics
	{
		 get { } //Length: 0
	}

	public IConfig Config
	{
		 get { } //Length: 0
	}

	public DataPlayer PlayerData
	{
		 get { } //Length: 0
	}

	public string PlayerId
	{
		 get { } //Length: 0
	}

	public long PlayerTimeCreate
	{
		 get { } //Length: 0
	}

	public IDataAnalytics get_Analytics() { }

	public IConfig get_Config() { }

	public DataPlayer get_PlayerData() { }

	public string get_PlayerId() { }

	public long get_PlayerTimeCreate() { }

	public T GetFeature() { }

}

