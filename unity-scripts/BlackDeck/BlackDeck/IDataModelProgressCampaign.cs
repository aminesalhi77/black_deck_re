namespace BlackDeck;

public interface IDataModelProgressCampaign
{
	int Status { get; }

	int Starts { get; }

	int GetWins(int difficult);

	int GetStars(int difficult);
}
