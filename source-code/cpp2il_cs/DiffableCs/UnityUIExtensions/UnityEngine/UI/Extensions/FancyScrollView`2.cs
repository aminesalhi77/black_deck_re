namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public abstract class FancyScrollView : MonoBehaviour
{
	[Range(0.01, 1)]
	[SerializeField]
	protected float cellInterval; //Field offset: 0x0
	[Range(0, 1)]
	[SerializeField]
	protected float scrollOffset; //Field offset: 0x0
	[SerializeField]
	protected bool loop; //Field offset: 0x0
	[SerializeField]
	protected Transform cellContainer; //Field offset: 0x0
	private readonly IList<FancyCell`2<TItemData, TContext>> pool; //Field offset: 0x0
	protected bool initialized; //Field offset: 0x0
	protected float currentPosition; //Field offset: 0x0
	[CompilerGenerated]
	private IList<TItemData> <ItemsSource>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly TContext <Context>k__BackingField; //Field offset: 0x0

	protected abstract GameObject CellPrefab
	{
		 get { } //Length: 0
	}

	protected TContext Context
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected IList<TItemData> ItemsSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected FancyScrollView`2() { }

	private int CircularIndex(int i, int size) { }

	protected abstract GameObject get_CellPrefab() { }

	[CompilerGenerated]
	protected TContext get_Context() { }

	[CompilerGenerated]
	protected IList<TItemData> get_ItemsSource() { }

	protected override void Initialize() { }

	protected override void Refresh() { }

	protected override void Relayout() { }

	private void ResizePool(float firstPosition) { }

	[CompilerGenerated]
	protected void set_ItemsSource(IList<TItemData> value) { }

	private void UpdateCells(float firstPosition, int firstIndex, bool forceRefresh) { }

	protected override void UpdateContents(IList<TItemData> itemsSource) { }

	protected override void UpdatePosition(float position) { }

	private void UpdatePosition(float position, bool forceRefresh) { }

}

