namespace BlackDeck;

public interface IBattleCardDamageInfo
{
	BigNumber Value { get; }

	bool IsEvasion { get; }

	bool IsBlock { get; }

	bool IsParry { get; }

	bool IsCritical { get; }

	bool IsTankArmor { get; }
}
