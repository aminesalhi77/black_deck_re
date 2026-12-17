namespace BlackDeck.Config;

internal class LiveOpsBattlePassTournamentData
{
	[FromCsv("%TournamentId")]
	[Nullable(1)]
	[SerializeField]
	public string tournamentId; //Field offset: 0x10
	[FromCsv("TournamentUnlockLevel")]
	[SerializeField]
	public int tournamentUnlockLevel; //Field offset: 0x18
	[FromCsv("IsAnyPassTournament")]
	[SerializeField]
	public bool isAnyPassTournament; //Field offset: 0x1C
	[FromCsv("IsDefaultTournament")]
	[SerializeField]
	public bool isDefaultTournament; //Field offset: 0x1D
	[FromCsv("IsPremiumTournament")]
	[SerializeField]
	public bool isPremiumTournament; //Field offset: 0x1E

	public LiveOpsBattlePassTournamentData() { }

}

