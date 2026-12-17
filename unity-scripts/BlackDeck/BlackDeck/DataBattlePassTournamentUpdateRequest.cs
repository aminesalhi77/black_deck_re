using Newtonsoft.Json;

namespace BlackDeck;

public class DataBattlePassTournamentUpdateRequest : BaseRequest<DataBattlePassTournamentUpdateRequest, DataBattlePassTournamentUpdateRequestResult>
{
	public string SeasonId;

	public string TournamentId;

	public int Income;

	public SourceData Source { get; }

	[JsonConstructor]
	public DataBattlePassTournamentUpdateRequest()
	{
	}

	public DataBattlePassTournamentUpdateRequest(string seasonId, string tournamentId, int income, SourceData source)
	{
	}
}
