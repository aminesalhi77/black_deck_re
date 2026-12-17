using UnityEngine;

namespace BlackDeck;

public interface IConfigLiveOpsBattlePass
{
	Color BackgroundColor { get; }

	string DefaultOfferId { get; }

	string PremiumOfferId { get; }

	int LevelExp { get; }

	int FirstBonusLevel { get; }

	int BonusLevelRepeat { get; }

	long AdsCooldown { get; }

	int AdsViewExp { get; }

	int LevelUnlockPrice { get; }

	int LevelsUnlockPrice5 { get; }

	int LevelsUnlockPrice10 { get; }

	string TournamentId { get; }

	int TournamentUnlockLevel { get; }

	bool IsAnyPassTournament { get; }

	bool IsDefaultTournament { get; }

	bool IsPremiumTournament { get; }

	string GetTournamentRulesKey();
}
