namespace BlackDeck;

public interface IDataModelProgressDungeonStage
{
	int Status { get; }

	int Starts { get; }

	int GetWins(int difficult);
}
