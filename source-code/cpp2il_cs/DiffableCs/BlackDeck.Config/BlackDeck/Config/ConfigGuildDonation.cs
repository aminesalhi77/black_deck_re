namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildDonation : IConfigGuildDonation
{
	[SerializeField]
	internal int limitChapter; //Field offset: 0x10
	[SerializeField]
	internal int requestLimit; //Field offset: 0x14
	[SerializeField]
	internal int donationLimit; //Field offset: 0x18
	[SerializeField]
	internal List<DataLootConfig> donationReward; //Field offset: 0x20
	[SerializeField]
	internal RarityType rarityType; //Field offset: 0x28

	public override int DonationLimit
	{
		 get { } //Length: 8
	}

	public override int LimitChapter
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 8
	}

	public RarityType RarityType
	{
		 get { } //Length: 8
	}

	public override int RequestLimit
	{
		 get { } //Length: 8
	}

	public ConfigGuildDonation(int limitChapter, int requestLimit, int donationLimit, RarityType rarity, List<DataLootConfig> loot) { }

	public override int get_DonationLimit() { }

	public override int get_LimitChapter() { }

	public override IReadOnlyList<IDataLootConfig> get_Loot() { }

	public RarityType get_RarityType() { }

	public override int get_RequestLimit() { }

}

