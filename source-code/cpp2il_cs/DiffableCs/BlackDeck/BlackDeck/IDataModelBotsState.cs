namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelBotsState
{

	public IReadOnlyList<ILiveOpsEntity> Bots
	{
		 get { } //Length: 0
	}

	public long CalculatedTime
	{
		 get { } //Length: 0
	}

	public int LastScreenOpenedPoints
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ILiveOpsEntity> get_Bots() { }

	public long get_CalculatedTime() { }

	public int get_LastScreenOpenedPoints() { }

}

