namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class MissionClaimRequestHandler : DataHandlerBase<MissionClaimRequest, MissionClaimResult>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<DataModelMission> <>9__6_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__7_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <CheckMissions>b__6_1(DataModelMission dataMission) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__7_0(IDataModelItem l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public MissionType missionType; //Field offset: 0x10
		public MissionTrigger resultTrigger; //Field offset: 0x14

		public <>c__DisplayClass3_0() { }

		internal bool <CheckQuests>b__0(DataModelMission dataMission) { }

		internal bool <CheckQuests>b__1(DataModelMission dataMission) { }

		[NullableContext(0)]
		internal bool <CheckQuests>b__2(DataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public MissionType missionType; //Field offset: 0x10
		public MissionTrigger resultTrigger; //Field offset: 0x14

		public <>c__DisplayClass4_0() { }

		internal bool <CheckGuildQuests>b__0(DataModelMission dataMission) { }

		internal bool <CheckGuildQuests>b__1(DataModelMission dataMission) { }

		[NullableContext(0)]
		internal bool <CheckGuildQuests>b__2(DataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public MissionType missionType; //Field offset: 0x10
		public int tier; //Field offset: 0x14
		public MissionTrigger resultTrigger; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal bool <CheckChallenges>b__0(DataModelMission dataMission) { }

		internal bool <CheckChallenges>b__1(DataModelMission dataMission) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_1
	{
		public int nextTier; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass5_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass5_1() { }

		internal bool <CheckChallenges>b__2(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public MissionType missionType; //Field offset: 0x10
		public int tier; //Field offset: 0x14

		public <>c__DisplayClass6_0() { }

		internal bool <CheckMissions>b__0(DataModelMission dataMission) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_1
	{
		public int nextTier; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass6_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass6_1() { }

		internal bool <CheckMissions>b__2(IDataModelMission m) { }

	}


	public MissionClaimRequestHandler() { }

	private void CheckChallenges(IDataRequestContext context, MissionClaimRequest request, MissionType missionType, MissionTrigger resultTrigger, MissionTrigger currentMissionTrigger, IGameRandom random, IGameTime time) { }

	private void CheckGuildQuests(IDataRequestContext context, MissionClaimRequest request, MissionType missionType, MissionTrigger resultTrigger, IGameRandom random, IGameTime time) { }

	private void CheckMissions(IDataRequestContext context, MissionClaimRequest request, MissionTrigger resultTrigger, MissionTrigger currentMissionTrigger, IGameRandom random, IGameTime time) { }

	private void CheckQuests(IDataRequestContext context, MissionClaimRequest request, MissionType missionType, MissionTrigger resultTrigger, MissionTrigger currentMissionTrigger, IGameRandom random, IGameTime time) { }

	private static DataModelMission GetMission(IEnumerable<DataModelMission> missions, string id) { }

	private static IReadOnlyList<DataModelMission> GetMissions(IEnumerable<DataModelMission> missions, Predicate<DataModelMission> predicate) { }

	protected virtual bool HandleRequest(MissionClaimRequest request, IDataRequestContext context) { }

	private static bool IsAll(IEnumerable<DataModelMission> missions, Predicate<DataModelMission> predicate) { }

}

