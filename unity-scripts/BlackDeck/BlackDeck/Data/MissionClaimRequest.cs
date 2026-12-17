using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class MissionClaimRequest : BaseRequest<MissionClaimRequest, MissionClaimResult>
{
	public string FirstMissionId;

	public DataTypes.MissionType FirstMissionType;

	public int FirstMissionTier;

	public IReadOnlyList<string> FirstMissionEventsId;

	public MissionTrigger FirstMissionTrigger;

	public List<string> MissionIds;

	public int CoinsFactor;

	public bool IsRewardFromAd;

	public int LootRandomSeed;
}
