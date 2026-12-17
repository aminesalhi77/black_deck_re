namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAdRewards
{

	public IReadOnlyList<IConfigAdRewardsBattleRewardCategory> BattleRewardCategories
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigAdRewardsBattleRewardCategory> get_BattleRewardCategories() { }

	public IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoots(string placeId, string category) { }

	public IConfigAdRewardsBattleRewardCategory GetCategory(string category) { }

	public IConfigAdRewardsPlace GetPlace(string placeId) { }

	public bool HasPlace(string placeId) { }

}

