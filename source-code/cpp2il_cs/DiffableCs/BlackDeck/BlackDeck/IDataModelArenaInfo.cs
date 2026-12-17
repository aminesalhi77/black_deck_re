namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelArenaInfo
{

	public IReadOnlyList<IDataModelArenaPlayer> Enemies
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelArenaLog> Logs
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelArenaPlayer> get_Enemies() { }

	public IReadOnlyList<IDataModelArenaLog> get_Logs() { }

}

