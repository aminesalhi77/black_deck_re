using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class LiveOpsBattlePassTournamentData
{
	[FromCsv("%TournamentId")]
	[SerializeField]
	public string tournamentId;

	[SerializeField]
	[FromCsv("TournamentUnlockLevel")]
	public int tournamentUnlockLevel;

	[SerializeField]
	[FromCsv("IsAnyPassTournament")]
	public bool isAnyPassTournament;

	[SerializeField]
	[FromCsv("IsDefaultTournament")]
	public bool isDefaultTournament;

	[FromCsv("IsPremiumTournament")]
	[SerializeField]
	public bool isPremiumTournament;
}
