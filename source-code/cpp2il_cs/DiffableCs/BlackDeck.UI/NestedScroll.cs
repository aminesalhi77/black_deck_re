//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class NestedScroll : EffectScroll
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public PointerEventData eventData; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <OnInitializePotentialDrag>b__0(IInitializePotentialDragHandler parent) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public PointerEventData eventData; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal void <OnDrag>b__0(IDragHandler parent) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public PointerEventData eventData; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal void <OnBeginDrag>b__0(IBeginDragHandler parent) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public PointerEventData eventData; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal void <OnEndDrag>b__0(IEndDragHandler parent) { }

	}

	public ScrollRect ParentScroll; //Field offset: 0x148
	private bool routeToParent; //Field offset: 0x150

	public NestedScroll() { }

	private void DoForParents(Action<T> action) { }

	public virtual void OnBeginDrag(PointerEventData eventData) { }

	public virtual void OnDrag(PointerEventData eventData) { }

	public virtual void OnEndDrag(PointerEventData eventData) { }

	public virtual void OnInitializePotentialDrag(PointerEventData eventData) { }

}

