namespace BlackDeck;

public sealed class CheatCardClassesUpgradeRequest : BaseRequest<CheatCardClassesUpgradeRequest, CheatCardClassesUpgradeResult>
{
	public ConfigEnums.CardClassType CardClass;

	public int Level;
}
