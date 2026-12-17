namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildBossDifficulty
{

	public IStageCardsConfig BossCard
	{
		 get { } //Length: 0
	}

	public int BossHp
	{
		 get { } //Length: 0
	}

	public string CardPoolTag
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGuildBossCard> Cards
	{
		 get { } //Length: 0
	}

	public Color Color
	{
		 get { } //Length: 0
	}

	public GuildBossDifficulty Difficulty
	{
		 get { } //Length: 0
	}

	public IConfigGuildBossReward Reward
	{
		 get { } //Length: 0
	}

	public IStageCardsConfig get_BossCard() { }

	public int get_BossHp() { }

	public string get_CardPoolTag() { }

	public IReadOnlyList<IConfigGuildBossCard> get_Cards() { }

	public Color get_Color() { }

	public GuildBossDifficulty get_Difficulty() { }

	public IConfigGuildBossReward get_Reward() { }

	public IConfigGuildBossCard GetRandomCard(IReadOnlyList<String> cardNames) { }

}

