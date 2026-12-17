namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class AdRewardResults : PlayFabBaseModel
{
	public List<AdRewardItemGranted> GrantedItems; //Field offset: 0x10
	public Dictionary<String, Int32> GrantedVirtualCurrencies; //Field offset: 0x18
	public Dictionary<String, Int32> IncrementedStatistics; //Field offset: 0x20

	public AdRewardResults() { }

}

