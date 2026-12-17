namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class MissionProgressPanel : MilestonesProgressPanel<MissionMilestonePoint>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__4_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataModelMission, Boolean> <>9__4_1; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataModelMission, Boolean> <>9__4_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Setup>b__4_0(IDataModelMission m) { }

		internal bool <Setup>b__4_1(IDataModelMission m) { }

		internal bool <Setup>b__4_2(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public int currentMilestoneIndex; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Func<IDataModelMission, Boolean> <>9__3; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal bool <Setup>b__3(IDataModelMission m) { }

	}

	[SerializeField]
	[Space]
	protected TMP_Text captionText; //Field offset: 0x70
	[SerializeField]
	protected TMP_Text counterText; //Field offset: 0x78

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public MissionProgressPanel() { }

	protected virtual string get_ElementPoolTag() { }

	public virtual void Setup(IEnumerable<IDataModelMission> milestones) { }

}

