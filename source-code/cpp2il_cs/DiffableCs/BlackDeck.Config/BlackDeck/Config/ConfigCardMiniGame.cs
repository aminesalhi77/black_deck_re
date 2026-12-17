namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigCardMiniGame : IConfigCardMiniGame
{
	[SerializeField]
	private string _cardImage; //Field offset: 0x10
	[SerializeField]
	private int _cardPower; //Field offset: 0x18
	[SerializeField]
	private List<ConfigLootMiniGame> _loots; //Field offset: 0x20

	public override string CardImage
	{
		 get { } //Length: 8
	}

	public override int CardPower
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigLootMiniGame> Loots
	{
		 get { } //Length: 8
	}

	internal ConfigCardMiniGame(string cardImage, int cardPower, List<ConfigLootMiniGame> loots) { }

	internal void AddRangeLoot(List<ConfigLootMiniGame> loots) { }

	public override string get_CardImage() { }

	public override int get_CardPower() { }

	public override IReadOnlyList<IConfigLootMiniGame> get_Loots() { }

}

