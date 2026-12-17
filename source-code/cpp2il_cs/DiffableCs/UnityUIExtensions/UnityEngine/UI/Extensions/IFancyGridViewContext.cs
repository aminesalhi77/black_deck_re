namespace UnityEngine.UI.Extensions;

[NullableContext(1)]
public interface IFancyGridViewContext : IFancyScrollRectContext, IFancyCellGroupContext
{

	public Func<Single> GetCellSize
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Func<Single> GetStartAxisSpacing
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Func<Single> get_GetCellSize() { }

	public Func<Single> get_GetStartAxisSpacing() { }

	public void set_GetCellSize(Func<Single> value) { }

	public void set_GetStartAxisSpacing(Func<Single> value) { }

}

