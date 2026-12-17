namespace UnityEngine.UI.Extensions;

public class FancyScrollRectContext : IFancyScrollRectContext
{
	[CompilerGenerated]
	private ScrollDirection <UnityEngine.UI.Extensions.IFancyScrollRectContext.ScrollDirection>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"ScrollSize", "ReuseMargin"})]
	private Func<ValueTuple`2<Single, Single>> <UnityEngine.UI.Extensions.IFancyScrollRectContext.CalculateScrollSize>k__BackingField; //Field offset: 0x18

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"ScrollSize", "ReuseMargin"})]
	private override Func<ValueTuple`2<Single, Single>> UnityEngine.UI.Extensions.IFancyScrollRectContext.CalculateScrollSize
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private override ScrollDirection UnityEngine.UI.Extensions.IFancyScrollRectContext.ScrollDirection
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FancyScrollRectContext() { }

	[CompilerGenerated]
	private override Func<ValueTuple`2<Single, Single>> UnityEngine.UI.Extensions.IFancyScrollRectContext.get_CalculateScrollSize() { }

	[CompilerGenerated]
	private override ScrollDirection UnityEngine.UI.Extensions.IFancyScrollRectContext.get_ScrollDirection() { }

	[CompilerGenerated]
	private override void UnityEngine.UI.Extensions.IFancyScrollRectContext.set_CalculateScrollSize(Func<ValueTuple`2<Single, Single>> value) { }

	[CompilerGenerated]
	private override void UnityEngine.UI.Extensions.IFancyScrollRectContext.set_ScrollDirection(ScrollDirection value) { }

}

