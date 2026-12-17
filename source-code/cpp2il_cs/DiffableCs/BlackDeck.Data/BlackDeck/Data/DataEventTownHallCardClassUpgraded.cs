namespace BlackDeck.Data;

public sealed class DataEventTownHallCardClassUpgraded : IDataEventTownHallCardClassUpgraded, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly CardClassType <ClassType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <ClassLevel>k__BackingField; //Field offset: 0x14

	public override int ClassLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override CardClassType ClassType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventTownHallCardClassUpgraded(CardClassType classType, int classLevel) { }

	[CompilerGenerated]
	public override int get_ClassLevel() { }

	[CompilerGenerated]
	public override CardClassType get_ClassType() { }

}

