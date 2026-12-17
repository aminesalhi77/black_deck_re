namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ConfigArenaLeagueDp : IConfigArenaLeagueDp
{
	[SerializeField]
	private Leagues league; //Field offset: 0x10
	[SerializeField]
	private Int32[] deckPower; //Field offset: 0x18
	[SerializeField]
	private Int32[] cups; //Field offset: 0x20
	[SerializeField]
	private int dailyLossesCount; //Field offset: 0x28

	public override Int32[] Cups
	{
		 get { } //Length: 8
	}

	public override int DailyLossesCount
	{
		 get { } //Length: 8
	}

	public override Int32[] DeckPower
	{
		 get { } //Length: 8
	}

	public override Leagues League
	{
		 get { } //Length: 8
	}

	public ConfigArenaLeagueDp() { }

	public override Int32[] get_Cups() { }

	public override int get_DailyLossesCount() { }

	public override Int32[] get_DeckPower() { }

	public override Leagues get_League() { }

}

