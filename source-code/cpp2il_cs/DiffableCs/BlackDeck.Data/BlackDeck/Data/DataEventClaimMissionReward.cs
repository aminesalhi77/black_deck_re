namespace BlackDeck.Data;

public class DataEventClaimMissionReward : IDataEventClaimMissionReward, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private IConfigMission <MissionConfig>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsRewardFromAd>k__BackingField; //Field offset: 0x18

	public override bool IsRewardFromAd
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[Nullable(1)]
	public override IConfigMission MissionConfig
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 8
	}

	public DataEventClaimMissionReward() { }

	[CompilerGenerated]
	public override bool get_IsRewardFromAd() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IConfigMission get_MissionConfig() { }

	[CompilerGenerated]
	public void set_IsRewardFromAd(bool value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_MissionConfig(IConfigMission value) { }

}

