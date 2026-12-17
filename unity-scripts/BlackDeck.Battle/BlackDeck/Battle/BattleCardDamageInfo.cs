namespace BlackDeck.Battle;

public sealed class BattleCardDamageInfo : IBattleCardDamageInfo
{
	public BigNumber Value { get; set; }

	public bool IsEvasion { get; set; }

	public bool IsBlock { get; set; }

	public bool IsParry { get; set; }

	public bool IsCritical { get; set; }

	public bool IsTankArmor { get; set; }
}
