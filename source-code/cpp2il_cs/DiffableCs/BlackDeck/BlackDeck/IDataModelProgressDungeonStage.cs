namespace BlackDeck;

public interface IDataModelProgressDungeonStage
{

	public int Starts
	{
		 get { } //Length: 0
	}

	public int Status
	{
		 get { } //Length: 0
	}

	public int get_Starts() { }

	public int get_Status() { }

	public int GetWins(int difficult) { }

}

