namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class RewardAdActivityResult : PlayFabResultCommon
{
	public string AdActivityEventId; //Field offset: 0x20
	public List<String> DebugResults; //Field offset: 0x28
	public string PlacementId; //Field offset: 0x30
	public string PlacementName; //Field offset: 0x38
	public Nullable<Int32> PlacementViewsRemaining; //Field offset: 0x40
	public Nullable<Double> PlacementViewsResetMinutes; //Field offset: 0x48
	public AdRewardResults RewardResults; //Field offset: 0x58

	public RewardAdActivityResult() { }

}

