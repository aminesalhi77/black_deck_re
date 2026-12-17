namespace Facebook.Unity;

internal class GetTournamentsResult : ResultBase, IGetTournamentsResult, IResult
{
	private TournamentResult[] Tournaments { set; }

	internal GetTournamentsResult(ResultContainer resultContainer)
		: base(null)
	{
	}
}
