namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigAdRewardsBattleRewardLoot : IConfigAdRewardsBattleRewardLoot
{
	[FromCsv("%StageRewardLoot")]
	[SerializeField]
	internal string placeId; //Field offset: 0x10
	[FromCsv("Category")]
	[SerializeField]
	internal string category; //Field offset: 0x18
	[FromCsv("Tag")]
	[SerializeField]
	internal string tag; //Field offset: 0x20
	[SerializeField]
	internal DataLootConfig loot; //Field offset: 0x28

	public override string Category
	{
		 get { } //Length: 8
	}

	public override IDataLootConfig Loot
	{
		 get { } //Length: 8
	}

	public override string PlaceId
	{
		 get { } //Length: 8
	}

	public override string Tag
	{
		 get { } //Length: 8
	}

	public ConfigAdRewardsBattleRewardLoot() { }

	public override string get_Category() { }

	public override IDataLootConfig get_Loot() { }

	public override string get_PlaceId() { }

	public override string get_Tag() { }

}

