namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class BattleDataDeadResult : IBattleDataDeadResult
{
	[CompilerGenerated]
	private string <CardConfigId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IReadOnlyList<String> <LastAttackingCardTags>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <TurnWhenDied>k__BackingField; //Field offset: 0x20

	[JsonProperty("card_config_id")]
	public private override string CardConfigId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("last_attacking_card_tags")]
	public private override IReadOnlyList<String> LastAttackingCardTags
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("turn_when_died")]
	public private override int TurnWhenDied
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public BattleDataDeadResult(string cardConfigId, IReadOnlyList<String> lastAttackingCardTags, int turnWhenDied) { }

	[CompilerGenerated]
	public override string get_CardConfigId() { }

	[CompilerGenerated]
	public override IReadOnlyList<String> get_LastAttackingCardTags() { }

	[CompilerGenerated]
	public override int get_TurnWhenDied() { }

	[CompilerGenerated]
	private void set_CardConfigId(string value) { }

	[CompilerGenerated]
	private void set_LastAttackingCardTags(IReadOnlyList<String> value) { }

	[CompilerGenerated]
	private void set_TurnWhenDied(int value) { }

}

