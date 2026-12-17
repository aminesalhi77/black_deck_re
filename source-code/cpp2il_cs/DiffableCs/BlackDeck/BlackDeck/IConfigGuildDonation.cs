namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildDonation
{

	public int DonationLimit
	{
		 get { } //Length: 0
	}

	public int LimitChapter
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 0
	}

	public int RequestLimit
	{
		 get { } //Length: 0
	}

	public int get_DonationLimit() { }

	public int get_LimitChapter() { }

	public IReadOnlyList<IDataLootConfig> get_Loot() { }

	public int get_RequestLimit() { }

}

