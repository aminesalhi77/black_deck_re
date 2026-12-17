namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigAdRewardsBattleRewardCategory : IConfigAdRewardsBattleRewardCategory
{
	[FromCsv("%StageRewardCategories")]
	[SerializeField]
	internal string category; //Field offset: 0x10
	[FromCsv("MaxDailyRewards")]
	[SerializeField]
	internal int maxDailyRewards; //Field offset: 0x18
	[FromCsv("MaxConsecutiveRewards")]
	[SerializeField]
	internal int maxConsecutiveRewards; //Field offset: 0x1C
	[FromCsv("Cooldown")]
	[SerializeField]
	internal int cooldown; //Field offset: 0x20
	[FromCsv("SkipCooldown")]
	[SerializeField]
	internal int skipCooldown; //Field offset: 0x24

	public override string Category
	{
		 get { } //Length: 8
	}

	public override int Cooldown
	{
		 get { } //Length: 8
	}

	public override int MaxConsecutiveRewards
	{
		 get { } //Length: 8
	}

	public override int MaxDailyRewards
	{
		 get { } //Length: 8
	}

	public override int SkipCooldown
	{
		 get { } //Length: 8
	}

	public ConfigAdRewardsBattleRewardCategory() { }

	public override string get_Category() { }

	public override int get_Cooldown() { }

	public override int get_MaxConsecutiveRewards() { }

	public override int get_MaxDailyRewards() { }

	public override int get_SkipCooldown() { }

}

