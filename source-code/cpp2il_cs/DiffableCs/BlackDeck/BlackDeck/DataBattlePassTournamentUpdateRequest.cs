namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataBattlePassTournamentUpdateRequest : BaseRequest<DataBattlePassTournamentUpdateRequest, DataBattlePassTournamentUpdateRequestResult>
{
	public string SeasonId; //Field offset: 0x48
	public string TournamentId; //Field offset: 0x50
	public int Income; //Field offset: 0x58
	[CompilerGenerated]
	private readonly SourceData <Source>k__BackingField; //Field offset: 0x60

	public SourceData Source
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	[JsonConstructor]
	public DataBattlePassTournamentUpdateRequest() { }

	public DataBattlePassTournamentUpdateRequest(string seasonId, string tournamentId, int income, SourceData source) { }

	[CompilerGenerated]
	public SourceData get_Source() { }

}

