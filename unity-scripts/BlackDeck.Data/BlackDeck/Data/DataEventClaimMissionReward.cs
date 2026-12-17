namespace BlackDeck.Data;

public class DataEventClaimMissionReward : IDataEventClaimMissionReward, IDataEventBase, IEventBase
{
	public IConfigMission MissionConfig { get; set; }

	public bool IsRewardFromAd { get; set; }
}
