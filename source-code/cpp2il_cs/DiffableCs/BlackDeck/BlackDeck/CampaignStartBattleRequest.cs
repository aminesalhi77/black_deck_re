namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class CampaignStartBattleRequest : BaseRequest<CampaignStartBattleRequest, CampaignStartBattleResult>
{
	public int Difficulty; //Field offset: 0x48
	public int Level; //Field offset: 0x4C
	public bool UseStamina; //Field offset: 0x50

	public CampaignStartBattleRequest() { }

}

