namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGodsUpgrade
{

	public int GetAbilityLevel(string cardName, int rank, AbilitySlot slot) { }

	public IEnumerable<Int32> GetAbilityRanks(string cardName, AbilitySlot slot) { }

	public float GetGlobalStrengthMultipl(int level) { }

	public int GetLevelUpPrice(int level) { }

	public int GetLevelUpReward(int rank) { }

	public int GetPromotePrice(int rank) { }

	public int GetPromoteReward(int rank) { }

	public int GetStrength(string cardName, int rank, int level) { }

}

