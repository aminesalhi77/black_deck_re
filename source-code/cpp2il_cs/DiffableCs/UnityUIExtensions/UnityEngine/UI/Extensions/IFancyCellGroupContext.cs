namespace UnityEngine.UI.Extensions;

[NullableContext(1)]
public interface IFancyCellGroupContext
{

	public GameObject CellTemplate
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Func<Int32> GetGroupCount
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public GameObject get_CellTemplate() { }

	public Func<Int32> get_GetGroupCount() { }

	public void set_CellTemplate(GameObject value) { }

	public void set_GetGroupCount(Func<Int32> value) { }

}

