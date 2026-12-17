namespace UnityEngine.UI.Extensions;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
[NullableContext(1)]
public abstract class FancyGridView : FancyScrollRect<TItemData[], TContext>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TItemData, TContext> <>9; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"item", "index"})]
		public static Func<TItemData, Int32, ValueTuple`2<TItemData, Int32>> <>9__16_0; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"item", "index"})]
		public static Func<ValueTuple`2<TItemData, Int32>, TItemData> <>9__16_2; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IGrouping`2<Int32, TItemData>, TItemData[]> <>9__16_3; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal ValueTuple<TItemData, Int32> <UpdateContents>b__16_0(TItemData item, int index) { }

		[NullableContext(0)]
		internal TItemData <UpdateContents>b__16_2(ValueTuple<TItemData, Int32> x) { }

		[NullableContext(0)]
		internal TItemData[] <UpdateContents>b__16_3(IGrouping<Int32, TItemData> group) { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	internal abstract class DefaultCellGroup : FancyCellGroup<TItemData, TContext>
	{

		protected DefaultCellGroup() { }

	}

	[SerializeField]
	protected float startAxisSpacing; //Field offset: 0x0
	[SerializeField]
	protected int startAxisCellCount; //Field offset: 0x0
	[SerializeField]
	protected Vector2 cellSize; //Field offset: 0x0
	[CompilerGenerated]
	private int <DataCount>k__BackingField; //Field offset: 0x0
	private GameObject cellGroupTemplate; //Field offset: 0x0

	protected virtual GameObject CellPrefab
	{
		 get { } //Length: 8
	}

	protected virtual float CellSize
	{
		 get { } //Length: 72
	}

	public private int DataCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected FancyGridView`2() { }

	[CompilerGenerated]
	private int <Initialize>b__13_0() { }

	[CompilerGenerated]
	private float <Initialize>b__13_1() { }

	[CompilerGenerated]
	private float <Initialize>b__13_2() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private int <UpdateContents>b__16_1(ValueTuple<TItemData, Int32> x) { }

	protected virtual GameObject get_CellPrefab() { }

	protected virtual float get_CellSize() { }

	[CompilerGenerated]
	public int get_DataCount() { }

	protected virtual void Initialize() { }

	protected virtual void JumpTo(int itemIndex, float alignment = 0.5) { }

	protected virtual void ScrollTo(int itemIndex, float duration, float alignment = 0.5, Action onComplete = null) { }

	protected virtual void ScrollTo(int itemIndex, float duration, Ease easing, float alignment = 0.5, Action onComplete = null) { }

	[CompilerGenerated]
	private void set_DataCount(int value) { }

	protected override void Setup(FancyCell<TItemData, TContext> cellTemplate) { }

	protected abstract void SetupCellTemplate() { }

	public override void UpdateContents(IList<TItemData> items) { }

}

