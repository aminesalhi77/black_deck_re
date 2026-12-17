namespace UnityEngine.UI.Extensions;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
[NullableContext(1)]
public abstract class FancyCellGroup : FancyCell<TItemData[], TContext>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TItemData, TContext> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<GameObject, FancyCell`2<TItemData, TContext>> <>9__4_1; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal FancyCell<TItemData, TContext> <InstantiateCells>b__4_1(GameObject x) { }

	}

	[CompilerGenerated]
	private FancyCell<TItemData, TContext>[] <Cells>k__BackingField; //Field offset: 0x0

	protected private override FancyCell<TItemData, TContext>[] Cells
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected FancyCellGroup`2() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private GameObject <InstantiateCells>b__4_0(int _) { }

	[CompilerGenerated]
	protected override FancyCell<TItemData, TContext>[] get_Cells() { }

	public virtual void Initialize() { }

	protected override FancyCell<TItemData, TContext>[] InstantiateCells() { }

	[CompilerGenerated]
	private void set_Cells(FancyCell<TItemData, TContext>[] value) { }

	public virtual void UpdateContent(TItemData[] contents) { }

	public virtual void UpdatePosition(float position) { }

}

