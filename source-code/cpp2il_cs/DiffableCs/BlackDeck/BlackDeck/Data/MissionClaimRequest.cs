namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class MissionClaimRequest : BaseRequest<MissionClaimRequest, MissionClaimResult>
{
	public string FirstMissionId; //Field offset: 0x48
	public MissionType FirstMissionType; //Field offset: 0x50
	public int FirstMissionTier; //Field offset: 0x54
	public IReadOnlyList<String> FirstMissionEventsId; //Field offset: 0x58
	public MissionTrigger FirstMissionTrigger; //Field offset: 0x60
	public List<String> MissionIds; //Field offset: 0x68
	public int CoinsFactor; //Field offset: 0x70
	public bool IsRewardFromAd; //Field offset: 0x74
	public int LootRandomSeed; //Field offset: 0x78

	public MissionClaimRequest() { }

}

