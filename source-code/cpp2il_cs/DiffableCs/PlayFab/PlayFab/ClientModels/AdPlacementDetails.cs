namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class AdPlacementDetails : PlayFabBaseModel
{
	public string PlacementId; //Field offset: 0x10
	public string PlacementName; //Field offset: 0x18
	public Nullable<Int32> PlacementViewsRemaining; //Field offset: 0x20
	public Nullable<Double> PlacementViewsResetMinutes; //Field offset: 0x28
	public string RewardAssetUrl; //Field offset: 0x38
	public string RewardDescription; //Field offset: 0x40
	public string RewardId; //Field offset: 0x48
	public string RewardName; //Field offset: 0x50

	public AdPlacementDetails() { }

}

