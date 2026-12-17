namespace BlackDeck;

public interface IDataEventClaimMissionReward : IDataEventBase, IEventBase
{

	public bool IsRewardFromAd
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public IConfigMission MissionConfig
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public bool get_IsRewardFromAd() { }

	[NullableContext(1)]
	public IConfigMission get_MissionConfig() { }

}

