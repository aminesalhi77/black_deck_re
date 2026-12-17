namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class MilestonesProgressPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TMilestonePoint> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Int32> <>9__12_0; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Int32> <>9__12_1; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <Setup>b__12_0(IDataModelMission m) { }

		[NullableContext(0)]
		internal int <Setup>b__12_1(IDataModelMission m) { }

	}

	[SerializeField]
	protected EffectScroll scrollRect; //Field offset: 0x0
	[SerializeField]
	protected HorizontalLayoutGroup layoutGroup; //Field offset: 0x0
	[SerializeField]
	[Space]
	protected RectTransform pointsContainer; //Field offset: 0x0
	[SerializeField]
	[Space]
	protected Slider progressSlider; //Field offset: 0x0
	[SerializeField]
	[Space]
	protected float progressSliderMinSize; //Field offset: 0x0
	[SerializeField]
	protected float progressSliderMinStepSize; //Field offset: 0x0
	private bool _isScrollRect; //Field offset: 0x0
	protected readonly List<TMilestonePoint> milestonePoints; //Field offset: 0x0
	protected float progressSliderSize; //Field offset: 0x0

	protected abstract string ElementPoolTag
	{
		 get { } //Length: 0
	}

	protected MilestonesProgressPanel`1() { }

	protected TMilestonePoint AddMilestonePoint(IDataModelMission mission, float progress) { }

	protected abstract string get_ElementPoolTag() { }

	public virtual void OnCreate() { }

	public override void ResetElement() { }

	protected void ScrollTo(int milestoneIndex) { }

	public override void Setup(IEnumerable<IDataModelMission> milestones) { }

}

