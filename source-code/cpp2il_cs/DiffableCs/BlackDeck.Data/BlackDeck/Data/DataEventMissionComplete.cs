namespace BlackDeck.Data;

public class DataEventMissionComplete : IDataEventMissionComplete, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly IDataModelMission <Mission>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override IDataModelMission Mission
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventMissionComplete(IDataModelMission mission) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IDataModelMission get_Mission() { }

}

