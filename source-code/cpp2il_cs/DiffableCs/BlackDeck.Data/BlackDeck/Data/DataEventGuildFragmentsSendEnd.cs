namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataEventGuildFragmentsSendEnd : IDataEventGuildFragmentsSendEnd, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly string <HelpId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <Loot>k__BackingField; //Field offset: 0x18

	public override string HelpId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataModelItem> Loot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventGuildFragmentsSendEnd(string helpId, IReadOnlyList<IDataModelItem> loot) { }

	[CompilerGenerated]
	public override string get_HelpId() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelItem> get_Loot() { }

}

