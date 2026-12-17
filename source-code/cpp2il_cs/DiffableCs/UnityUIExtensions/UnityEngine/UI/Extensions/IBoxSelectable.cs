namespace UnityEngine.UI.Extensions;

[NullableContext(1)]
public interface IBoxSelectable
{

	public bool preSelected
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool selected
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Transform transform
	{
		 get { } //Length: 0
	}

	public bool get_preSelected() { }

	public bool get_selected() { }

	public Transform get_transform() { }

	public void set_preSelected(bool value) { }

	public void set_selected(bool value) { }

}

