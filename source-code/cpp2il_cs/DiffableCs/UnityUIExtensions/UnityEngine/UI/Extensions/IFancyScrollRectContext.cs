namespace UnityEngine.UI.Extensions;

public interface IFancyScrollRectContext
{

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"ScrollSize", "ReuseMargin"})]
	public Func<ValueTuple`2<Single, Single>> CalculateScrollSize
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public ScrollDirection ScrollDirection
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Func<ValueTuple`2<Single, Single>> get_CalculateScrollSize() { }

	public ScrollDirection get_ScrollDirection() { }

	public void set_CalculateScrollSize(Func<ValueTuple`2<Single, Single>> value) { }

	public void set_ScrollDirection(ScrollDirection value) { }

}

