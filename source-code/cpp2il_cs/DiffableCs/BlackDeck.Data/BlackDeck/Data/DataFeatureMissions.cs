namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureMissions : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigMissionCondition, Boolean> <>9__7_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IConfigMissionCondition, String> <>9__7_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetMissionTag>b__7_0(IConfigMissionCondition c) { }

		[NullableContext(0)]
		internal string <GetMissionTag>b__7_1(IConfigMissionCondition condition) { }

	}

	private DataFeatureGuilds _dataFeatureGuilds; //Field offset: 0x20
	private DataFeaturePlayer _dataFeaturePlayer; //Field offset: 0x28
	private DataFeatureLiveOps _dataFeatureLiveOps; //Field offset: 0x30
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x38
	private HashSet<String> effectTags; //Field offset: 0x40

	public DataFeatureMissions() { }

	public IDataModelMission GetMission(Func<IDataModelMission, Boolean> predicate) { }

	public IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, Boolean> predicate) { }

	private IEnumerable<String> GetMissionTag(IConfigMission mission) { }

	public bool IsMissionLock(MissionType type) { }

	public bool IsValidTags(IReadOnlyList<String> tag) { }

	internal virtual void OnInitialize(IDataContext context) { }

}

