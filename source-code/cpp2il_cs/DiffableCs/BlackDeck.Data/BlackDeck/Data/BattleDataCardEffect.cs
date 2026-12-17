namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class BattleDataCardEffect : IBattleDataCardEffect
{
	[CompilerGenerated]
	private string <TargetCardId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsTargetCardEnemy>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <SourceCardId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private List<String> <Tags>k__BackingField; //Field offset: 0x28

	[JsonProperty("is_target_card_enemy")]
	public private override bool IsTargetCardEnemy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("source_card_id")]
	public private override string SourceCardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("tags")]
	public private override List<String> Tags
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("target_card_id")]
	public private override string TargetCardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public BattleDataCardEffect(string targetCardId, bool isTargetCardEnemy, string sourceCardId, List<String> tags) { }

	[CompilerGenerated]
	public override bool get_IsTargetCardEnemy() { }

	[CompilerGenerated]
	public override string get_SourceCardId() { }

	[CompilerGenerated]
	public override List<String> get_Tags() { }

	[CompilerGenerated]
	public override string get_TargetCardId() { }

	[CompilerGenerated]
	private void set_IsTargetCardEnemy(bool value) { }

	[CompilerGenerated]
	private void set_SourceCardId(string value) { }

	[CompilerGenerated]
	private void set_Tags(List<String> value) { }

	[CompilerGenerated]
	private void set_TargetCardId(string value) { }

}

