namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventCardAbilityUpgraded : IDataEventCardAbilityUpgraded, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IDataModelCard <OldCard>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HashSet<AbilitySlot> <Skills>k__BackingField; //Field offset: 0x20

	public override string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IDataModelCard OldCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override HashSet<AbilitySlot> Skills
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventCardAbilityUpgraded(string cardId, IDataModelCard oldCard, HashSet<AbilitySlot> skills) { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override IDataModelCard get_OldCard() { }

	[CompilerGenerated]
	public override HashSet<AbilitySlot> get_Skills() { }

}

