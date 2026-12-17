namespace BlackDeck.Data;

public sealed class AutoGrindingBattleRequest : BaseRequest<AutoGrindingBattleRequest, AutoGrindingBattleResult>
{
	public ConfigEnums.GameMode GameMode;

	public int Price;
}
