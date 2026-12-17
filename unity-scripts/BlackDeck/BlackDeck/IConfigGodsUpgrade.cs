using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGodsUpgrade
{
	int GetStrength(string cardName, int rank, int level);

	int GetAbilityLevel(string cardName, int rank, ConfigEnums.AbilitySlot slot);

	int GetPromotePrice(int rank);

	int GetPromoteReward(int rank);

	int GetLevelUpPrice(int level);

	int GetLevelUpReward(int rank);

	float GetGlobalStrengthMultipl(int level);

	IEnumerable<int> GetAbilityRanks(string cardName, ConfigEnums.AbilitySlot slot);
}
