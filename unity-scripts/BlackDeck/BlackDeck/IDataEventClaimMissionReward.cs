namespace BlackDeck;

public interface IDataEventClaimMissionReward : IDataEventBase, IEventBase
{
	IConfigMission MissionConfig { get; }

	bool IsRewardFromAd { get; }
}
