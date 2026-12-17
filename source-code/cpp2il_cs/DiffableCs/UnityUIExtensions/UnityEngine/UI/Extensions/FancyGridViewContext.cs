namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class FancyGridViewContext : IFancyGridViewContext, IFancyScrollRectContext, IFancyCellGroupContext
{
	[CompilerGenerated]
	private ScrollDirection <UnityEngine.UI.Extensions.IFancyScrollRectContext.ScrollDirection>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"ScrollSize", "ReuseMargin"})]
	private Func<ValueTuple`2<Single, Single>> <UnityEngine.UI.Extensions.IFancyScrollRectContext.CalculateScrollSize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private GameObject <UnityEngine.UI.Extensions.IFancyCellGroupContext.CellTemplate>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Func<Int32> <UnityEngine.UI.Extensions.IFancyCellGroupContext.GetGroupCount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Func<Single> <UnityEngine.UI.Extensions.IFancyGridViewContext.GetStartAxisSpacing>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Func<Single> <UnityEngine.UI.Extensions.IFancyGridViewContext.GetCellSize>k__BackingField; //Field offset: 0x38

	private override GameObject UnityEngine.UI.Extensions.IFancyCellGroupContext.CellTemplate
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private override Func<Int32> UnityEngine.UI.Extensions.IFancyCellGroupContext.GetGroupCount
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private override Func<Single> UnityEngine.UI.Extensions.IFancyGridViewContext.GetCellSize
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private override Func<Single> UnityEngine.UI.Extensions.IFancyGridViewContext.GetStartAxisSpacing
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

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

	public FancyGridViewContext() { }

	[CompilerGenerated]
	private override GameObject UnityEngine.UI.Extensions.IFancyCellGroupContext.get_CellTemplate() { }

	[CompilerGenerated]
	private override Func<Int32> UnityEngine.UI.Extensions.IFancyCellGroupContext.get_GetGroupCount() { }

	[CompilerGenerated]
	private override void UnityEngine.UI.Extensions.IFancyCellGroupContext.set_CellTemplate(GameObject value) { }

	[CompilerGenerated]
	private override void UnityEngine.UI.Extensions.IFancyCellGroupContext.set_GetGroupCount(Func<Int32> value) { }

	[CompilerGenerated]
	private override Func<Single> UnityEngine.UI.Extensions.IFancyGridViewContext.get_GetCellSize() { }

	[CompilerGenerated]
	private override Func<Single> UnityEngine.UI.Extensions.IFancyGridViewContext.get_GetStartAxisSpacing() { }

	[CompilerGenerated]
	private override void UnityEngine.UI.Extensions.IFancyGridViewContext.set_GetCellSize(Func<Single> value) { }

	[CompilerGenerated]
	private override void UnityEngine.UI.Extensions.IFancyGridViewContext.set_GetStartAxisSpacing(Func<Single> value) { }

	[CompilerGenerated]
	private override Func<ValueTuple`2<Single, Single>> UnityEngine.UI.Extensions.IFancyScrollRectContext.get_CalculateScrollSize() { }

	[CompilerGenerated]
	private override ScrollDirection UnityEngine.UI.Extensions.IFancyScrollRectContext.get_ScrollDirection() { }

	[CompilerGenerated]
	private override void UnityEngine.UI.Extensions.IFancyScrollRectContext.set_CalculateScrollSize(Func<ValueTuple`2<Single, Single>> value) { }

	[CompilerGenerated]
	private override void UnityEngine.UI.Extensions.IFancyScrollRectContext.set_ScrollDirection(ScrollDirection value) { }

}

