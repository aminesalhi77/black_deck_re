namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AdRewardsConfig", menuName = "ScriptableObject/Ads/AdRewardsConfig", order = 103)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigAdRewards : BaseConfig, IConfigAdRewards, IAutoConfigurable
{
	[SerializeField]
	internal List<ConfigAdRewardsPlace> places; //Field offset: 0x18
	[SerializeField]
	internal List<ConfigAdRewardsBattleRewardCategory> battleRewardCategories; //Field offset: 0x20
	[SerializeField]
	internal List<ConfigAdRewardsBattleRewardLoot> battleRewardLoots; //Field offset: 0x28
	private Dictionary<String, IConfigAdRewardsPlace> _placesCache; //Field offset: 0x30
	private Dictionary<String, IConfigAdRewardsBattleRewardCategory> _battleRewardCategoriesCache; //Field offset: 0x38
	private Dictionary<String, Dictionary`2<String, List`1<IConfigAdRewardsBattleRewardLoot>>> _battleRewardLootsCache; //Field offset: 0x40

	public override IReadOnlyList<IConfigAdRewardsBattleRewardCategory> BattleRewardCategories
	{
		 get { } //Length: 8
	}

	private Dictionary<String, IConfigAdRewardsPlace> PlacesCache
	{
		private get { } //Length: 500
	}

	public ConfigAdRewards() { }

	public override IReadOnlyList<IConfigAdRewardsBattleRewardCategory> get_BattleRewardCategories() { }

	private Dictionary<String, IConfigAdRewardsPlace> get_PlacesCache() { }

	public override IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoots(string placeId, string category) { }

	public override IConfigAdRewardsBattleRewardCategory GetCategory(string category) { }

	public override IConfigAdRewardsPlace GetPlace(string placeId) { }

	public override bool HasPlace(string placeId) { }

	public override void UpdateConfig(bool strict) { }

}

