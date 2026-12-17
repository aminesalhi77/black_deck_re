namespace BlackDeck;

[NullableContext(1)]
public interface IConfigMiniGame
{

	public IConfigCardMiniGame AllyCard
	{
		 get { } //Length: 0
	}

	public bool Closable
	{
		 get { } //Length: 0
	}

	public MiniGameMode Mode
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> Reward
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigStepMiniGame> Steps
	{
		 get { } //Length: 0
	}

	public IConfigCardMiniGame get_AllyCard() { }

	public bool get_Closable() { }

	public MiniGameMode get_Mode() { }

	public IReadOnlyList<IDataLootConfig> get_Reward() { }

	public IReadOnlyList<IConfigStepMiniGame> get_Steps() { }

}

