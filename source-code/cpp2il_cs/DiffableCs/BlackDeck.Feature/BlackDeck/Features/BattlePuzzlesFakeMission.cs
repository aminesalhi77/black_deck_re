namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class BattlePuzzlesFakeMission : IDataModelMission
{
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Tier>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly MissionType <Type>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly MissionTrigger <Trigger>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IConfigMission <Config>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsAvailable>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <IsCollected>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private readonly bool <IsComplete>k__BackingField; //Field offset: 0x32
	[CompilerGenerated]
	private readonly bool <IsLocked>k__BackingField; //Field offset: 0x33
	[CompilerGenerated]
	private readonly int <ValueCurrent>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly int <TargetValue>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IDataModelMission <PrevMission>k__BackingField; //Field offset: 0x40
	private IReadOnlyList<IDataModelItem> _reward; //Field offset: 0x48

	public override IConfigMission Config
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsCollected
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsComplete
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsLocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IDataModelMission PrevMission
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int TargetValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int Tier
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override MissionTrigger Trigger
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override MissionType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int ValueCurrent
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePuzzlesFakeMission(bool isComplete, int valueCurrent, int targetValue, IReadOnlyList<IDataModelItem> reward) { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelMission.GetReward(IGameRandom random) { }

	public override void CheckIsAvailable(IDataRootModelMissions missions) { }

	public override void ClearRewardCache() { }

	[CompilerGenerated]
	public override IConfigMission get_Config() { }

	[CompilerGenerated]
	public override string get_Id() { }

	[CompilerGenerated]
	public override bool get_IsAvailable() { }

	[CompilerGenerated]
	public override bool get_IsCollected() { }

	[CompilerGenerated]
	public override bool get_IsComplete() { }

	[CompilerGenerated]
	public override bool get_IsLocked() { }

	[CompilerGenerated]
	public override IDataModelMission get_PrevMission() { }

	[CompilerGenerated]
	public override int get_TargetValue() { }

	[CompilerGenerated]
	public override int get_Tier() { }

	[CompilerGenerated]
	public override MissionTrigger get_Trigger() { }

	[CompilerGenerated]
	public override MissionType get_Type() { }

	[CompilerGenerated]
	public override int get_ValueCurrent() { }

}

