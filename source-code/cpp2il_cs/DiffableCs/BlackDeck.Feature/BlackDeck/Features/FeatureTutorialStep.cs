namespace BlackDeck.Features;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class FeatureTutorialStep : FeatureTutorialBase<IConfigTutorialStep>, IFeatureTutorialStep
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__4_6; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <CanRun>b__4_6(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public FeatureTutorialStep <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigGuildWar configGuildWar; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal bool <CanRun>b__0(string d) { }

		[NullableContext(0)]
		internal bool <CanRun>b__1(IDataModelMission mission) { }

		[NullableContext(0)]
		internal bool <CanRun>b__2(IDataModelMission mission) { }

		[NullableContext(0)]
		internal bool <CanRun>b__3(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <CanRun>b__4(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <CanRun>b__5(IDeckCard card) { }

	}

	private static readonly ILogger Logger; //Field offset: 0x0

	public bool LogicOnly
	{
		 get { } //Length: 1324
	}

	private static FeatureTutorialStep() { }

	public FeatureTutorialStep(IConfigTutorialStep configStep, bool isComplete) { }

	public virtual bool CanRun(TutorialPlace place, TutorialPhase phase, int turn, int battleStage, int rank, int lastStage, string claimedMission, bool isBanned, IEnumerable<IDataModelMission> notClaimedMissions, IEnumerable<IDataModelMission> notCompleteMissions, IReadOnlyList<IDeckCard> playerCards) { }

	public bool get_LogicOnly() { }

	public virtual string ToString() { }

}

