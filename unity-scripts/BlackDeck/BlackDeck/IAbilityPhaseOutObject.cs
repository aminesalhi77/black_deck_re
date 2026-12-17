namespace BlackDeck;

public interface IAbilityPhaseOutObject : IConfigAbilityBase
{
	ConfigEnums.AbilityPhaseOutType PhaseOutType { get; }
}
