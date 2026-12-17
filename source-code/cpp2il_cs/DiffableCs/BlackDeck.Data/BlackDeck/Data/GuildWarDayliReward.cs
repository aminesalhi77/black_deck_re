namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarDayliReward : IGuildWarDayliReward
{
	[CompilerGenerated]
	private readonly string <WarId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <MvpDefenseLoot>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <MvpAttackLoot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <Loot>k__BackingField; //Field offset: 0x28

	[JsonProperty("loot")]
	public override IReadOnlyList<IDataModelItem> Loot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[JsonProperty("mvp_attack_loot")]
	public override IReadOnlyList<IDataModelItem> MvpAttackLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[JsonProperty("mvp_defense_loot")]
	public override IReadOnlyList<IDataModelItem> MvpDefenseLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[JsonProperty("war_id")]
	public override string WarId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GuildWarDayliReward() { }

	public GuildWarDayliReward(string warId, IReadOnlyList<IDataModelItem> mvpDefenseLoot, IReadOnlyList<IDataModelItem> mvpAttackLoot, IReadOnlyList<IDataModelItem> loot) { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelItem> get_Loot() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelItem> get_MvpAttackLoot() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelItem> get_MvpDefenseLoot() { }

	[CompilerGenerated]
	public override string get_WarId() { }

}

