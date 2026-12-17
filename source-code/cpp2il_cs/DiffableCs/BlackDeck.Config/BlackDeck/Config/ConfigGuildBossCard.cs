namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildBossCard : IConfigGuildBossCard
{
	[SerializeField]
	internal StageCardsConfig card; //Field offset: 0x10
	[SerializeField]
	internal int weight; //Field offset: 0x18
	[SerializeField]
	internal int limit; //Field offset: 0x1C

	public override IStageCardsConfig Card
	{
		 get { } //Length: 8
	}

	public override int Limit
	{
		 get { } //Length: 8
	}

	public override int Weight
	{
		 get { } //Length: 8
	}

	public ConfigGuildBossCard(string cardId) { }

	public override IStageCardsConfig get_Card() { }

	public override int get_Limit() { }

	public override int get_Weight() { }

}

