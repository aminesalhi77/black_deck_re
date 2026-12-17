namespace BlackDeck;

public sealed class CampaignStartBattleRequest : BaseRequest<CampaignStartBattleRequest, CampaignStartBattleResult>
{
	public int Difficulty;

	public int Level;

	public bool UseStamina;
}
